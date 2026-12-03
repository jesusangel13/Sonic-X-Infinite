using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;

[InitializeOnLoad]
public static class RadicalObjectPlayTest
{
    const string Dir="Logs/RadicalReplacement_20261124/ObjectPlay/";
    static bool active,prepared;static double start,next;static int shot;
    static RadicalBuildingAnimation group;
    static Dictionary<string,Matrix4x4[]> initial=new Dictionary<string,Matrix4x4[]>();
    static Dictionary<string,float> deltas=new Dictionary<string,float>();
    static Dictionary<string,Transform[]> bones=new Dictionary<string,Transform[]>();
    static RadicalObjectPlayTest(){EditorApplication.update+=Tick;Application.logMessageReceived+=(m,s,t)=>{if(active&&(t==LogType.Error||t==LogType.Exception))File.AppendAllText(Dir+"errors.txt",m+"\n"+s+"\n");};}
    static void Tick()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            if(File.Exists(Dir+"play.request"))
            {
                File.Delete(Dir+"play.request");
                if(SceneManager.GetActiveScene().path!="Assets/SonicXInfinite/Integracion/Scenes/RadicalHighway_Act1_Sonic.unity")throw new Exception("Only Act 1 integration can be tested.");
                active=true;prepared=false;shot=0;start=EditorApplication.timeSinceStartup;next=0;
                initial.Clear();deltas.Clear();bones.Clear();File.WriteAllText(Dir+"errors.txt","");File.WriteAllText(Dir+"samples.jsonl","");
                EditorApplication.isPlaying=true;
            }
            if(!active)return;
            if(EditorApplication.timeSinceStartup-start>65){Finish();return;}
            if(!EditorApplication.isPlaying)return;
            if(!group)group=UnityEngine.Object.FindObjectsByType<RadicalBuildingAnimation>(FindObjectsSortMode.None).FirstOrDefault(g=>g.name=="Radical Highway — objetos animados");
            if(!group)return;
            if(!prepared)
            {
                if(!group.IsPlaying)return;
                prepared=true;start=EditorApplication.timeSinceStartup;
                foreach(var b in group.buildings)
                {
                    // Ensure off-screen clips are evaluated during this test as well.
                    b.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    if(bones.ContainsKey(b.clip.name))continue;
                    bones[b.clip.name]=b.animator.GetComponentsInChildren<Transform>();
                    initial[b.clip.name]=bones[b.clip.name].Select(t=>t.localToWorldMatrix).ToArray();deltas[b.clip.name]=0;
                }
            }
            double elapsed=EditorApplication.timeSinceStartup-start;
            if(EditorApplication.timeSinceStartup>next)
            {
                next=EditorApplication.timeSinceStartup+.5;
                foreach(var pair in bones)
                {
                    var matrices=pair.Value.Select(t=>t.localToWorldMatrix).ToArray();
                    for(int j=0;j<matrices.Length;j++)for(int k=0;k<16;k++)
                    {
                        float value=matrices[j][k];if(float.IsNaN(value)||float.IsInfinity(value))throw new Exception("Nonfinite building transform");
                        deltas[pair.Key]=Mathf.Max(deltas[pair.Key],Mathf.Abs(value-initial[pair.Key][j][k]));
                    }
                }
                File.AppendAllText(Dir+"samples.jsonl",JsonConvert.SerializeObject(new {elapsed,playing=group.IsPlaying,instances=group.buildings.Length,motion=deltas})+"\n");
            }
            if((shot==0&&elapsed>.5)||(shot==1&&elapsed>8)||(shot==2&&elapsed>21)||(shot==3&&elapsed>25)){ScreenCapture.CaptureScreenshot(Dir+"buildings_"+shot+".png");shot++;}
            if(elapsed>26)Finish();
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.AppendAllText(Dir+"errors.txt",e+"\n");Finish();}
    }
    static void Finish()
    {
        if(prepared)File.WriteAllText(Dir+"summary.json",JsonConvert.SerializeObject(new {seconds=EditorApplication.timeSinceStartup-start,instances=group?group.buildings.Length:0,clips=deltas,allClipsMoved=deltas.Count==12&&deltas.Values.All(x=>x>.001f),looping=group?group.buildings.All(b=>b.clip.isLooping):false},Formatting.Indented));
        active=false;prepared=false;group=null;EditorApplication.isPlaying=false;
    }
}
