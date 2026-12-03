using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using SonicXInfinite.Integracion;
[InitializeOnLoad] public static class SilverMejoraBridge {
 const string R="Assets/SonicXInfinite/Integracion/Informes/";const string Q="Temp/SilverIntegrationRequests/mejora.request";
 static VideoPlayer vp;static RenderTexture rt;static int vi;static bool ready;static double captureAfter;static double deadline;static readonly double[] times={0,5,12,25,45,70,100};
 static SilverMejoraBridge(){EditorApplication.update+=Tick;}
 static void Tick(){
  if(vp){if(ready&&EditorApplication.timeSinceStartup>captureAfter&&vp.time>=times[vi]-.2){ready=false;Capture();}else if(EditorApplication.timeSinceStartup>deadline){File.AppendAllText(R+"Video_local.txt","Timeout en muestra "+vi+"\n");StopVideo();} }
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(Q))return;
  string command;try{command=File.ReadAllText(Q).Trim();File.Delete(Q);}catch(IOException){return;}
  try{if(command=="audit")Audit();if(command=="video")Video();if(command=="play")EditorApplication.isPlaying=true;if(command=="stop")EditorApplication.isPlaying=false;}catch(Exception e){File.WriteAllText(R+"Mejora_error.txt",e.ToString());Debug.LogException(e);}
 }
 static void Audit(){var sc=SceneManager.GetActiveScene();var all=sc.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();var lines=new List<string>{"Scene="+sc.path,"Dirty="+sc.isDirty,"Play="+EditorApplication.isPlaying};
 foreach(var g in sc.GetRootGameObjects())lines.Add("ROOT "+g.name+" "+g.transform.position);
 foreach(var t in all.Where(t=>t.name=="SpawnPoint"||t.name.Contains("Ring")||t.name.Contains("lava")||t.name.Contains("LIGHTING")||t.name.Contains("VOLUMES")))lines.Add("OBJECT "+t.name+" pos="+t.position+" components="+string.Join(",",t.GetComponents<Component>().Where(c=>c).Select(c=>c.GetType().FullName)));
 foreach(var b in UnityEngine.Object.FindObjectsByType<SilverChaseBattle>(FindObjectsInactive.Include,FindObjectsSortMode.None))lines.Add("BOSS "+b.name+" pos="+b.transform.position+" actions="+string.Join(",",b.actions.Where(a=>a).Select(a=>a.name)));
 foreach(var c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include,FindObjectsSortMode.None))lines.Add("CAMERA "+c.name+" active="+c.enabled+" pos="+c.transform.position);
 foreach(var g in AssetDatabase.FindAssets("Ring t:Prefab").Select(AssetDatabase.GUIDToAssetPath))lines.Add("RING_PREFAB "+g);
 File.WriteAllLines(R+"Mejora_auditoria.txt",lines);}
 static void Video(){if(vp)return;var go=new GameObject("Local video reference sampler"){hideFlags=HideFlags.HideAndDontSave};vp=go.AddComponent<VideoPlayer>();vp.url=@"C:\Users\jesus\Videos\Grabaciones de pantalla\Grabación de pantalla 2026-11-12 095946.mp4";vp.source=VideoSource.Url;vp.audioOutputMode=VideoAudioOutputMode.None;rt=new RenderTexture(960,540,0);rt.Create();vp.renderMode=VideoRenderMode.RenderTexture;vp.targetTexture=rt;vp.playOnAwake=false;vp.errorReceived+=(p,e)=>{File.AppendAllText(R+"Video_local.txt",e);StopVideo();};vp.prepareCompleted+=p=>{File.WriteAllText(R+"Video_local.txt",$"Duration={p.length}; fps={p.frameRate}; dimensions={p.width}x{p.height}\n");vi=0;Seek();};vp.seekCompleted+=p=>{captureAfter=EditorApplication.timeSinceStartup+.4;ready=true;};deadline=EditorApplication.timeSinceStartup+60;vp.Prepare();}
 static void Seek(){if(!vp)return;if(vi>=times.Length||times[vi]>=vp.length){StopVideo();return;}vp.Play();vp.time=Math.Min(times[vi]+.1,vp.length-.1);deadline=EditorApplication.timeSinceStartup+30;}
 static void Capture(){var old=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();RenderTexture.active=old;File.WriteAllBytes(R+"Video_local_"+times[vi]+"s.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);File.AppendAllText(R+"Video_local.txt","Captured "+vp.time+"\n");vi++;Seek();}
 static void StopVideo(){if(vp)UnityEngine.Object.DestroyImmediate(vp.gameObject);vp=null;if(rt){rt.Release();UnityEngine.Object.DestroyImmediate(rt);}rt=null;}
}

