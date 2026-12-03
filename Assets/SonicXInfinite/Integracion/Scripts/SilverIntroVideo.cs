using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent] public sealed class SilverIntroVideo:MonoBehaviour {
  public VideoClip clip;
  public float DisplayAspect => image&&image.rectTransform.rect.height>0?image.rectTransform.rect.width/image.rectTransform.rect.height:0;
  public AudioSource VideoAudio => audioSource;
  public bool Ready {get;private set;} public bool Visible {get;private set;} public long Frame=>player?player.frame:-1;public double TimeSeconds=>player?player.time:0;
  VideoPlayer player;AudioSource audioSource;RenderTexture texture;GameObject canvas;RawImage image;Action completed;Action failed;float preparedAt;bool running;
  public void Begin(Action finish,Action fallback){Stop();completed=finish;failed=fallback;running=true;Ready=false;Visible=false;preparedAt=Time.unscaledTime;
   canvas=new GameObject("Silver intro video",typeof(RectTransform),typeof(Canvas));var c=canvas.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=32760;
   var background=new GameObject("Letterbox",typeof(RectTransform),typeof(Image));background.transform.SetParent(canvas.transform,false);background.GetComponent<Image>().color=Color.black;var bg=background.GetComponent<RectTransform>();bg.anchorMin=Vector2.zero;bg.anchorMax=Vector2.one;bg.offsetMin=bg.offsetMax=Vector2.zero;
   var surface=new GameObject("Video surface",typeof(RectTransform),typeof(RawImage));surface.transform.SetParent(canvas.transform,false);image=surface.GetComponent<RawImage>();image.color=Color.black;var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
   texture=new RenderTexture((int)clip.width,(int)clip.height,0,RenderTextureFormat.ARGB32);texture.name="Silver intro frame";texture.Create();image.texture=texture;
   var aspect=surface.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=(float)clip.width/clip.height;
   player=gameObject.AddComponent<VideoPlayer>();player.playOnAwake=false;player.source=VideoSource.VideoClip;player.clip=clip;player.renderMode=VideoRenderMode.RenderTexture;player.targetTexture=texture;player.aspectRatio=VideoAspectRatio.FitInside;player.audioOutputMode=VideoAudioOutputMode.AudioSource;audioSource=gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;audioSource.spatialBlend=0;audioSource.volume=1;var music=GetComponent<SilverBattleMusic>();if(music&&music.source)audioSource.outputAudioMixerGroup=music.source.outputAudioMixerGroup;player.controlledAudioTrackCount=1;player.EnableAudioTrack(0,true);player.SetTargetAudioSource(0,audioSource);player.isLooping=false;player.waitForFirstFrame=true;player.skipOnDrop=false;player.playbackSpeed=1;player.sendFrameReadyEvents=true;player.timeUpdateMode=VideoTimeUpdateMode.GameTime;
   player.prepareCompleted+=Prepared;player.frameReady+=FirstFrame;player.loopPointReached+=Ended;player.errorReceived+=Error;player.Prepare();
  }
  void Prepared(VideoPlayer video){if(!running)return;Ready=true;video.Play();}
  void FirstFrame(VideoPlayer video,long frame){if(!running)return;Visible=true;image.color=Color.white;}
  void Ended(VideoPlayer video){var callback=completed;Stop();callback?.Invoke();}
  void Error(VideoPlayer video,string message){Debug.LogWarning("Silver intro video: "+message);Fallback();}
  void Update(){if(running&&(((!Ready||!Visible)&&Time.unscaledTime-preparedAt>15)))Fallback();}
  void Fallback(){var callback=failed;Stop();callback?.Invoke();}
  public void Stop(){running=false;Ready=false;Visible=false;if(player){player.prepareCompleted-=Prepared;player.frameReady-=FirstFrame;player.loopPointReached-=Ended;player.errorReceived-=Error;player.Stop();Destroy(player);player=null;}if(audioSource){audioSource.Stop();Destroy(audioSource);audioSource=null;}if(canvas)Destroy(canvas);canvas=null;if(texture){texture.Release();Destroy(texture);}texture=null;completed=null;failed=null;}
  void OnDisable(){Stop();}
 }
}






