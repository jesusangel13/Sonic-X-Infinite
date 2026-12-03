using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.System.IK;
[InitializeOnLoad]
public static class RadicalHighFeetReview
{
 static string Folder=>RadicalHighVideoReview.Folder;static double start;static CharacterBase sonic;static CharacterIKController ik;static int phase;
 static RadicalHighFeetReview(){if(File.Exists(Folder+"/feet.request"))EditorApplication.update+=Tick;}
 static void Tick(){if(!EditorApplication.isPlaying)return;if(phase==0){if(!File.Exists(Folder+"/feet.request"))return;sonic=UnityEngine.Object.FindAnyObjectByType<CharacterBase>();if(!sonic||sonic.StateMachine==null)return;File.Delete(Folder+"/feet.request");ik=sonic.GetComponentInChildren<CharacterIKController>();start=EditorApplication.timeSinceStartup;phase=1;}
 if(EditorApplication.timeSinceStartup-start<2)return;var report="Phase="+phase+" animation="+sonic.Animation.StateAnimator.GetCurrentAnimationState()+" root="+sonic.transform.position+"\n";
 foreach(var c in ik.GetComponentsInChildren<TwoBoneIKConstraint>())report+=c.name+" weight="+c.weight+" tip="+c.data.tip.position+" tipEuler="+c.data.tip.eulerAngles+" target="+c.data.target.position+" rotation="+c.data.target.eulerAngles+"\n";
 File.AppendAllText(Folder+"/feet-baseline.txt",report);ScreenCapture.CaptureScreenshot(Folder+"/feet-"+phase+".png");
 if(phase==1){ik.enabled=false;foreach(var c in ik.GetComponentsInChildren<TwoBoneIKConstraint>())c.weight=0;phase=2;start=EditorApplication.timeSinceStartup;}
 else{EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
}
