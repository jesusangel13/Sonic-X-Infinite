using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
[InitializeOnLoad]public static class RadicalHighRevisionFinish {
 const string Folder=RadicalHighRevisionAudit.Folder;
 static RadicalHighRevisionFinish(){EditorApplication.delayCall+=Run;}
 static void Run(){if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"/finish.request"))return;File.Delete(Folder+"/finish.request");try{
 var b=new StringBuilder();foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None))b.AppendLine("CAMERA "+c.GetInstanceID()+" "+EditorJsonUtility.ToJson(c)+" "+EditorJsonUtility.ToJson(c.transform));File.WriteAllText(Folder+"/cameras-after.txt",b.ToString());
 ProfilerDriver.LoadProfile(Path.GetFullPath(Folder+"/RevisionGameplay.raw"),false);int first=ProfilerDriver.firstFrameIndex,last=ProfilerDriver.lastFrameIndex,count=0;var sums=new System.Collections.Generic.Dictionary<string,double>();b.Clear();double gpu=0;int gpuCount=0;for(int f=first+1;f<=last;f+=Math.Max(1,(last-first)/12)){using(var data=ProfilerDriver.GetRawFrameDataView(f,0)){if(!data.valid)continue;count++;for(int i=0;i<data.sampleCount;i++){var n=data.GetSampleName(i);if(!sums.ContainsKey(n))sums[n]=0;sums[n]+=data.GetSampleTimeMs(i);}}}b.AppendLine("Unity Profiler raw frames "+first+".."+last+" sampled="+count+". Inclusive CPU markers overlap. GPU timer unavailable unless captured by platform.");foreach(var s in sums.OrderByDescending(p=>p.Value).Take(25))b.AppendLine(s.Key+" averageMs="+(s.Value/Math.Max(1,count)).ToString("F4"));File.WriteAllText(Folder+"/profiler-summary.txt",b.ToString());
 AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(SceneManager.GetActiveScene());Debug.Log("REVISION FINAL SAVE COMPLETE");}catch(Exception e){File.WriteAllText(Folder+"/finish-error.txt",e.ToString());Debug.LogException(e);}}
}

// Final saved-state verification.
