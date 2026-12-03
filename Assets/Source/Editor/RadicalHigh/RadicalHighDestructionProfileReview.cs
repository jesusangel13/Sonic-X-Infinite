using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
[InitializeOnLoad]
public static class RadicalHighDestructionProfileReview
{
 static RadicalHighDestructionProfileReview(){EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var folder=RadicalHighDynamicSetup.Folder;if(EditorApplication.isPlaying||!File.Exists(folder+"/profile-review.request"))return;File.Delete(folder+"/profile-review.request");
  ProfilerDriver.LoadProfile(Path.GetFullPath(folder+"/DestructionProfile.raw"),false);int first=ProfilerDriver.firstFrameIndex,last=ProfilerDriver.lastFrameIndex,count=0;var totals=new Dictionary<string,double>();
  for(int f=first+1;f<=last;f+=Math.Max(1,(last-first)/12))
  {
   using(var data=ProfilerDriver.GetRawFrameDataView(f,0))
   {
    if(!data.valid)continue;count++;
    for(int i=0;i<data.sampleCount;i++){var name=data.GetSampleName(i);double time=data.GetSampleTimeMs(i);if(!totals.ContainsKey(name))totals[name]=0;totals[name]+=time;}
   }
  }
  File.WriteAllText(folder+"/profiler-summary.txt",$"Unity Profiler raw capture frames={first}..{last}; sampled={count}. Inclusive CPU times overlap between parent/child samples.\n"+string.Join("\n",totals.OrderByDescending(p=>p.Value).Take(30).Select(p=>p.Key+" averageMs="+(p.Value/Math.Max(1,count)).ToString("F4"))));
 }
}
