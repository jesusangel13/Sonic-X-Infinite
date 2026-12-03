using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class RadicalCityBuildingPlayTest
{
    const string Dir="Logs/RadicalReplacement_20261124/AllCityPlay/";
    static bool active,prepared;static double start,next;static int shot,maxMoved,upperMoved,lowerMoved;
    static RadicalCityBuildingMotion city;static Vector3[] initial;static bool[] above;
    static Transform[] road;static Vector3[] roadInitial;static float maxRoadDelta,maxOffset;
    static RadicalCityBuildingPlayTest(){EditorApplication.update+=Tick;Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");
                if(SceneManager.GetActiveScene().path!="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity")throw new Exception("Wrong scene.");
                active=true;prepared=false;start=EditorApplication.timeSinceStartup;next=0;shot=0;maxMoved=0;upperMoved=0;lowerMoved=0;maxRoadDelta=0;maxOffset=0;
                File.WriteAllText(Dir+"errors.txt","");File.WriteAllText(Dir+"samples.jsonl","");EditorApplication.isPlaying=true;
            }
            if(!active)return;
            if(EditorApplication.timeSinceStartup-start>55){Finish();return;}
            if(!EditorApplication.isPlaying)return;
            if(!city)city=UnityEngine.Object.FindAnyObjectByType<RadicalCityBuildingMotion>();
            if(!city)return;
            if(!prepared)
            {
                prepared=true;start=EditorApplication.timeSinceStartup;
                initial=city.targets.Select(t=>t.transform.localPosition).ToArray();
                above=city.targets.Select(t=>Vector3.Dot(t.transform.parent.TransformDirection(t.localDirection),Vector3.up)>0).ToArray();
                road=UnityEngine.Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Select(c=>c.transform).ToArray();roadInitial=road.Select(t=>t.position).ToArray();
            }
            double elapsed=EditorApplication.timeSinceStartup-start;
            if(EditorApplication.timeSinceStartup>next)
            {
                next=EditorApplication.timeSinceStartup+.4;int moved=0,upper=0,lower=0;
                for(int i=0;i<initial.Length;i++)
                {
                    var position=city.targets[i].transform.localPosition;
                    if(float.IsNaN(position.y)||float.IsInfinity(position.y))throw new Exception("Invalid building position.");
                    if(Vector3.Distance(position,initial[i])>.01f){moved++;if(above[i])upper++;else lower++;}
                }
                maxMoved=Math.Max(maxMoved,moved);upperMoved=Math.Max(upperMoved,upper);lowerMoved=Math.Max(lowerMoved,lower);maxOffset=Mathf.Max(maxOffset,Mathf.Abs(city.CurrentOffset));
                for(int i=0;i<road.Length;i++)maxRoadDelta=Mathf.Max(maxRoadDelta,Vector3.Distance(roadInitial[i],road[i].position));
                File.AppendAllText(Dir+"samples.jsonl",JsonConvert.SerializeObject(new {elapsed,moved,upper,lower,offset=city.CurrentOffset,maxRoadDelta})+"\n");
            }
            if((shot==0&&elapsed>.7)||(shot==1&&elapsed>8)||(shot==2&&elapsed>18)){ScreenCapture.CaptureScreenshot(Dir+"city_"+shot+".png");shot++;}
            if(elapsed>22)Finish();
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");Finish();}
    }
    static void Finish()
    {
        if(prepared)File.WriteAllText(Dir+"summary.json",JsonConvert.SerializeObject(new {seconds=EditorApplication.timeSinceStartup-start,targets=city.targets.Length,maxMoved,upperMoved,lowerMoved,maxOffset,roadColliders=road.Length,maxRoadDelta,allMoved=maxMoved==city.targets.Length,nativeClipsStillPlaying=UnityEngine.Object.FindAnyObjectByType<RadicalBuildingAnimation>()?.IsPlaying},Formatting.Indented));
        active=false;prepared=false;city=null;EditorApplication.isPlaying=false;
    }
}
