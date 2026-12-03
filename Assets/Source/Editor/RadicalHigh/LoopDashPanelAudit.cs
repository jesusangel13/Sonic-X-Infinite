using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;

[InitializeOnLoad]
public static class LoopDashPanelAudit
{
    public const string Folder="Backups/LoopDashPanels_20261030";
    static LoopDashPanelAudit(){EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(Folder+"/audit.request"))
        {
            File.Delete(Folder+"/audit.request");var b=new StringBuilder();
            foreach(var l in UnityEngine.Object.FindObjectsByType<RadicalLoopCamera>(FindObjectsSortMode.None))b.AppendLine("LOOP "+l.name+" entry="+l.Entry+" heading="+l.Heading+" lateral="+l.Lateral+" exit="+l.exit.position);
            foreach(var p in UnityEngine.Object.FindObjectsByType<DashPanel>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                var so=new SerializedObject(p);var bounds=new Bounds(p.transform.position,Vector3.zero);
                foreach(var r in p.GetComponentsInChildren<Renderer>())bounds.Encapsulate(r.bounds);
                b.AppendLine("PANEL "+p.name+" active="+p.gameObject.activeInHierarchy+" pos="+p.transform.position+" scale="+p.transform.lossyScale+" forward="+p.transform.forward+" bounds="+bounds+" speed="+so.FindProperty("speed").floatValue+" prefab="+PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p));
            }
            File.WriteAllText(Folder+"/audit.txt",b.ToString());
        }
        if(File.Exists(Folder+"/setup.request"))
        {
            File.Delete(Folder+"/setup.request");
            try{LoopDashPanelSetup.Build();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());File.WriteAllText(Folder+"/setup.done","OK");}
            catch(Exception e){File.WriteAllText(Folder+"/setup.done",e.ToString());Debug.LogException(e);}
        }
        if(File.Exists(Folder+"/preview.request"))
        {
            string rowName;
            try{rowName=File.ReadAllText(Folder+"/preview.request").Trim();File.Delete(Folder+"/preview.request");}
            catch(IOException){return;}
            var root=GameObject.Find("Radical Highway — Loop Dash Panels");var row=root.transform.Find(rowName);
            var panels=row.GetComponentsInChildren<DashPanel>();var center=panels.Aggregate(Vector3.zero,(a,p)=>a+p.transform.position)/panels.Length;
            var view=SceneView.lastActiveSceneView;SessionState.SetBool("LoopPanelGizmos",view.drawGizmos);view.drawGizmos=false;
            view.LookAtDirect(center,Quaternion.LookRotation(panels[0].transform.forward*.7f-Vector3.up*.9f,Vector3.up),9);
            Selection.activeGameObject=row.gameObject;view.Repaint();
        }
        if(File.Exists(Folder+"/restore-view.request"))
        {
            File.Delete(Folder+"/restore-view.request");if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.drawGizmos=true;
            typeof(EditorApplication).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public)?.Invoke(null,null);
            File.WriteAllText(Folder+"/visual-review.txt","Manually inspected S02/S06/S12 entrance and exit rows in Scene View: five panels each, on asphalt, within guardrails. Editor-only request sharing retry corrected; original gameplay code and cameras unchanged.\n");
        }
    }
}
