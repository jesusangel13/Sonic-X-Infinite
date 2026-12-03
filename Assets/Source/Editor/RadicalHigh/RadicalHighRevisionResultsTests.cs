using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using TMPro;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.GoalRing;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Gameplay.UI;
using Object=UnityEngine.Object;
[InitializeOnLoad] public static class RadicalHighRevisionResultsTests {
 static string Folder=>RadicalHighRevisionAudit.Folder;static int phase;static float start;static GoalRing goal;static AudioSource music;static bool fading;static float previous;static EditorWindow view;static int oldSize;
 static RadicalHighRevisionResultsTests(){if(File.Exists(Folder+"/results-test.request")){EditorApplication.update+=Tick;EditorApplication.delayCall+=()=>EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlaying&&!File.Exists(Folder+"/ui.request"))EditorApplication.isPlaying=true;};}}
 static void Log(string s)=>File.AppendAllText(Folder+"/results-tests.txt",s+"\n");
 public static void Resolution(int w,int h){var asm=typeof(Editor).Assembly;var gv=asm.GetType("UnityEditor.GameView");view=EditorWindow.GetWindow(gv);var p=gv.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);if(phase==0)oldSize=(int)p.GetValue(view);var sizes=asm.GetType("UnityEditor.GameViewSizes");var instance=sizes.GetProperty("instance",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(asm.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});var size=Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object[]{Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),w,h,"Validación "+w+"x"+h},null);group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int i=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null)+(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null)-1;p.SetValue(view,i);view.Repaint();}
 static void Tick(){if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;try{
 if(phase==0){var d=Object.FindAnyObjectByType<RadicalHighEncounterDirector>();if(!d||!d.Player||Time.time<3)return;File.Delete(Folder+"/results-test.request");Resolution(1920,1080);d.enabled=false;foreach(var a in d.Traffic)a.gameObject.SetActive(false);foreach(var a in Object.FindObjectsByType<RadicalHighAirEncounter>())a.enabled=false;var p=d.Player;p.Flags.Clear();p.Rigidbody.linearVelocity=Vector3.zero;Stage.Instance.Data.Time=188.1f;Stage.Instance.Data.Score=999999;Stage.Instance.Data.RingCount=125;music=Object.FindObjectsByType<AudioSource>().Single(a=>a.clip&&a.clip.name.Contains("Fusion Remix"));previous=music.volume;goal=Object.FindAnyObjectByType<GoalRing>();goal.OnEnter(p.Model.Collision,p);start=Time.time;phase=1;return;}
 if(phase==1){fading|=music.volume<previous&&music.volume>0;previous=music.volume;if(Time.time-start<12)return;Log("Native goal: stage="+Stage.Instance.Data.State+" fade="+fading+" stopped="+!music.isPlaying+" volume="+music.volume+" SonicRT="+(goal.CurrentGoalScreen.GetComponentInChildren<UnityEngine.UI.RawImage>().texture!=null));Audit();ScreenCapture.CaptureScreenshot(Folder+"/results-1920x1080.png");start=Time.time;phase=2;return;}
 if(phase==2){if(Time.time-start<1)return;Resolution(1440,1080);start=Time.time;phase=3;return;}
 if(phase==3){if(Time.time-start<2)return;Audit();ScreenCapture.CaptureScreenshot(Folder+"/results-1440x1080.png");start=Time.time;phase=4;return;}
 if(phase==4){if(Time.time-start<1)return;Resolution(2560,1080);start=Time.time;phase=5;return;}
 if(phase==5){if(Time.time-start<2)return;Audit();ScreenCapture.CaptureScreenshot(Folder+"/results-2560x1080.png");start=Time.time;phase=6;return;}
 if(phase==6){if(Time.time-start<1)return;goal.CurrentGoalScreen.Restart();start=Time.time;phase=7;return;}
 if(phase==7){if(Time.time-start<8)return;var m=Object.FindObjectsByType<AudioSource>().FirstOrDefault(a=>a.clip&&a.clip.name.Contains("Fusion Remix"));Log("Native restart music="+(m&&m.isPlaying)+" seconds="+(m?m.time:0)+" volume="+(m?m.volume:0)+" level="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}
 }catch(Exception e){Log("FAIL "+e);EditorApplication.update-=Tick;EditorApplication.isPlaying=false;}}
 static void Audit(){Canvas.ForceUpdateCanvases();var texts=goal.CurrentGoalScreen.GetComponentsInChildren<TMP_Text>(true);foreach(var t in texts){t.ForceMeshUpdate();if(t.isTextOverflowing)Log("OVERFLOW "+Screen.width+" "+t.name+"="+t.text+" preferred="+t.preferredWidth+" rect="+t.rectTransform.rect);}Log("Layout "+Screen.width+"x"+Screen.height+" titleLines="+texts.First(t=>t.name=="Title").textInfo.lineCount);}
}


// Retry native resolution tests.


