using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using SonicXInfinite.Integracion;
[InitializeOnLoad] public static class ConfigurarVideoIntroSilver {
 const string R="Assets/SonicXInfinite/Integracion/",Q="Temp/SilverIntegrationRequests/intro_video.request";
 static bool armed,testing,captured;static double start,next;
 static ConfigurarVideoIntroSilver(){EditorApplication.update+=Tick;}
 static void Tick(){if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  if(!EditorApplication.isPlaying){testing=false;if(!File.Exists(Q)||EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)return;try{File.Delete(Q);Build();armed=true;EditorApplication.EnterPlaymode();}catch(Exception e){Debug.LogException(e);}return;}
  if(!armed)return;if(!testing){testing=true;captured=false;start=EditorApplication.timeSinceStartup;next=0;File.WriteAllText(R+"Informes/Intro_video_PlayMode.txt","Actual video playback and music continuity test. No combat hits arranged.\n");}
  double elapsed=EditorApplication.timeSinceStartup-start;if(elapsed<next)return;next=elapsed+2;
  var b=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();if(!b)return;var p=SilverChaseBattle.GameplayPlayer();var v=b.presentation?b.presentation.video:null;var m=b.GetComponent<SilverBattleMusic>();
  File.AppendAllText(R+"Informes/Intro_video_PlayMode.txt",$"elapsed={elapsed:F2}; state={b.State}; intro={b.PresentationActive}; complete={b.presentation?.Completed}; ready={v?.Ready}; visible={v?.Visible}; frame={v?.Frame}; videoTime={v?.TimeSeconds:F2}; music={m?.Playing}; starts={m?.Starts}; musicTime={m?.source.time:F2}; input={p?.Input.PlayerInput.inputIsActive}; aspect={v?.DisplayAspect:F4}; videoAudio={v?.VideoAudio?.isPlaying}; videoVolume={v?.VideoAudio?.volume}\n");
  if(!captured&&v&&v.Visible&&v.TimeSeconds>5){captured=true;ScreenCapture.CaptureScreenshot(Path.GetFullPath(R+"Informes/Silver_intro_video_Game.png"));}
  if(elapsed>23){armed=false;testing=false;EditorApplication.ExitPlaymode();}
 }
 static void Build(){if(SceneManager.GetActiveScene().path!="Assets/Source/Scenes/Stages/jefe.unity")throw new Exception("Open jefe before configuring its intro.");string path=R+"Videos/Silver_Intro_Blender.mp4";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(VideoClipImporter)AssetImporter.GetAtPath(path);var settings=importer.defaultTargetSettings;if(settings.enableTranscoding){settings.enableTranscoding=false;settings.codec=VideoCodec.H264;importer.defaultTargetSettings=settings;importer.SaveAndReimport();}var clip=AssetDatabase.LoadAssetAtPath<VideoClip>(path);if(!clip)throw new Exception("Video import failed.");var b=UnityEngine.Object.FindAnyObjectByType<SilverChaseBattle>();if(!b||!b.presentation)throw new Exception("Existing battle presentation missing.");var v=b.GetComponent<SilverIntroVideo>();if(!v)v=b.gameObject.AddComponent<SilverIntroVideo>();v.clip=clip;b.presentation.video=v;EditorUtility.SetDirty(b.presentation);EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();File.WriteAllText(R+"Informes/Intro_video_configuracion.txt",$"User Blender export: {clip.name}; seconds={clip.length}; size={clip.width}x{clip.height}; music retains original single SilverBattleMusic source. Original video audio enabled at volume 1 with 6dB gain and limiter; 16:9 fitted inside viewport with black margins. Original Timeline retained only as error fallback.");}
}




