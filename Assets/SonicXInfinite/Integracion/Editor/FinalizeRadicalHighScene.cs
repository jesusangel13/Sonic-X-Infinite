using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class FinalizeRadicalHighScene
{
    const string Dir="Logs/RadicalPromotion_20261126/";
    const string Source="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity";
    const string Destination="Assets/Source/Scenes/Stages/radicalHigh.unity";
    static bool testing,groundRail;static double began;static int errors;
    static FinalizeRadicalHighScene()
    {
        EditorApplication.update+=Tick;
        Application.logMessageReceived+=(m,s,t)=>{if(testing&&(t==LogType.Error||t==LogType.Exception)){errors++;File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");}};
    }
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&File.Exists(Dir+"focus.request")){File.Delete(Dir+"focus.request");if(SceneView.lastActiveSceneView){SceneView.lastActiveSceneView.LookAt(new Vector3(0,65,45),Quaternion.Euler(15,-35,0),65);SceneView.lastActiveSceneView.Repaint();}}
            if(!EditorApplication.isPlayingOrWillChangePlaymode&&File.Exists(Dir+"promote.request"))
            {
                File.Delete(Dir+"promote.request");
                if(SceneManager.GetActiveScene().isDirty)throw new Exception("Unsaved scene edits must be preserved before replacement.");
                string guid=AssetDatabase.AssetPathToGUID(Destination);
                var scene=EditorSceneManager.OpenScene(Source);
                if(!scene.GetRootGameObjects().Any(g=>g.GetComponentInChildren<RadicalBridgeRailStart>(true)))throw new Exception("New bridge integration missing.");
                if(!EditorSceneManager.SaveScene(scene,Destination))throw new Exception("Scene replacement could not be saved.");
                AssetDatabase.SaveAssets();
                if(AssetDatabase.AssetPathToGUID(Destination)!=guid)throw new Exception("Scene GUID changed unexpectedly.");
                File.WriteAllText(Dir+"promotion.json",JsonConvert.SerializeObject(new{source=Source,destination=Destination,guid,activeScene=SceneManager.GetActiveScene().path,buildEntry=EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path==Destination)},Formatting.Indented));
                testing=true;groundRail=false;errors=0;began=EditorApplication.timeSinceStartup;File.WriteAllText(Dir+"errors.txt","");EditorApplication.isPlaying=true;
            }
            if(!testing)return;
            if(EditorApplication.isPlaying)
            {
                var driver=UnityEngine.Object.FindAnyObjectByType<RadicalBridgeRailStart>();
                groundRail|=driver&&driver.Began;
                if(Time.timeSinceLevelLoad>6)Finish("completed");
            }
            if(testing&&EditorApplication.timeSinceStartup-began>40)Finish("timeout");
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");if(testing)Finish("exception");}
    }
    static void Finish(string reason)
    {
        var music=UnityEngine.Object.FindAnyObjectByType<RadicalAct1Music>();
        File.WriteAllText(Dir+"play.json",JsonConvert.SerializeObject(new{reason,scene=SceneManager.GetActiveScene().path,bridgeStarted=groundRail,musicPlaying=music&&music.Source&&music.Source.isPlaying,errors,activeRenderers=UnityEngine.Object.FindObjectsByType<Renderer>().Count(r=>r.enabled)},Formatting.Indented));
        testing=false;EditorApplication.isPlaying=false;
    }
}

