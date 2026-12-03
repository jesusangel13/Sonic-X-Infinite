using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;
[InitializeOnLoad]
public static class RadicalHighVideoReview
{
 public const string Folder="Backups/RadicalHigh_20261015_before_ambush_grind";
 static VideoPlayer player;static GameObject owner;static RenderTexture target;static int shot;static bool waiting;static double started;
 static RadicalHighVideoReview(){EditorApplication.delayCall+=Begin;}
 static void Begin(){if(!File.Exists(Folder+"/video.request"))return;File.Delete(Folder+"/video.request");owner=new GameObject("Temporary video review"){hideFlags=HideFlags.HideAndDontSave};player=owner.AddComponent<VideoPlayer>();player.url="C:/Users/jesus/AppData/Local/Packages/Microsoft.ScreenSketch_8wekyb3d8bbwe/TempState/Recordings/20261015-1450-44.1465895.mp4";player.audioOutputMode=VideoAudioOutputMode.None;player.renderMode=VideoRenderMode.RenderTexture;target=new RenderTexture(1280,720,0);player.targetTexture=target;player.sendFrameReadyEvents=true;player.frameReady+=Frame;player.errorReceived+=(p,s)=>{File.WriteAllText(Folder+"/video-error.txt",s);Cleanup();};player.Prepare();started=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
 static void Tick(){if(!player)return;if(EditorApplication.timeSinceStartup-started>45){Cleanup();return;}if(!player.isPrepared||waiting)return;if(shot==0)File.WriteAllText(Folder+"/video-info.txt",$"duration={player.length} frames={player.frameCount} fps={player.frameRate}");if(shot>=12){Cleanup();return;}waiting=true;player.time=player.length*(shot+.15)/12;player.Play();}
 static void Frame(VideoPlayer p,long frame){if(!waiting)return;p.Pause();RenderTexture.active=target;var t=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,target.width,target.height),0,0);t.Apply();RenderTexture.active=null;File.WriteAllBytes(Folder+"/video-frame-"+shot.ToString("00")+".png",t.EncodeToPNG());Object.DestroyImmediate(t);shot++;waiting=false;}
 static void Cleanup(){EditorApplication.update-=Tick;if(owner)Object.DestroyImmediate(owner);if(target){target.Release();Object.DestroyImmediate(target);}}
}
