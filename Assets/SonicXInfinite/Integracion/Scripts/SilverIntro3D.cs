using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using SurgeEngine.Source.Code.Core.Character.System;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent,DefaultExecutionOrder(500)] public sealed class SilverIntro3D:MonoBehaviour {
  public Transform contentPivot;public Ev430CurveRig rig;public PlayableDirector director;public Camera outputCamera;public Camera[] shotCameras;public TextAsset montageJson;
  public SkinnedMeshRenderer silver;public Mesh silverFullMesh,silverArmsMesh;public AudioSource effects;public Transform psiHand;public ParticleSystem psiFlash;
  [Range(0,.2f)] public float handGlowSurfaceOffset=.14f;
  public Vector3 endSonicFoot,endForward=Vector3.forward;public Volume cinematicVolume;public Canvas barsCanvas;public RectTransform[] bars;
  public GameObject blackout; [Range(.1f,.2f)] public float blackSeconds=.15f; public bool IsBlack {get;private set;} float blackUntil; public float duration=16,blendSeconds=0;public bool IsRunning {get;private set;}public int Completed {get;private set;}public int CurrentShot {get;private set;}=-1;
  public float CurrentFrame {get;private set;}public float TimeSeconds=>(float)director.time;
  Ev430Montage data;Renderer[][] visibility;Camera gameplay;Action finished;float began;bool activeFlash;Rect view;
  public void Begin(CharacterBase player,Action onFinished){
   Cancel();data=JsonUtility.FromJson<Ev430Montage>(montageJson.text);gameplay=player.Camera.GetCamera();finished=onFinished;
   var roots=contentPivot.GetComponentsInChildren<Renderer>(true);visibility=new Renderer[data.visibility.Length][];
   for(int i=0;i<visibility.Length;i++)visibility[i]=Array.FindAll(roots,r=>r.name==data.visibility[i].name);
   contentPivot.gameObject.SetActive(true);cinematicVolume.gameObject.SetActive(true);if(barsCanvas)barsCanvas.gameObject.SetActive(true);
   Vector3 direction=Vector3.ProjectOnPlane(player.transform.forward,Vector3.up).normalized;
   var rotation=Quaternion.AngleAxis(Vector3.SignedAngle(endForward,direction,Vector3.up),Vector3.up);
   contentPivot.SetPositionAndRotation(Vector3.zero,rotation);
   Vector3 ground=player.transform.position-Vector3.up*.9f;
   if(Physics.Raycast(player.transform.position+Vector3.up*3,Vector3.down,out var hit,8,player.Config.castLayer,QueryTriggerInteraction.Ignore))ground=hit.point;
   contentPivot.position=ground-contentPivot.TransformPoint(endSonicFoot);
   rig.Evaluate(0,true);foreach(var camera in shotCameras)camera.enabled=false;
   IsBlack=false;if(blackout)blackout.SetActive(false);outputCamera.cullingMask=1<<31;outputCamera.clearFlags=CameraClearFlags.Skybox;CurrentShot=-1;activeFlash=false;began=Time.time;IsRunning=true;outputCamera.enabled=true;
   director.time=0;director.stopped+=Ended;director.Play();director.Evaluate();UpdateShot(0);
  }
  void LateUpdate(){if(!IsRunning)return;if(IsBlack){if(Time.unscaledTime>=blackUntil)Finish();return;}float t=Mathf.Clamp((float)director.time,0,duration);UpdateShot(t);if(t>=duration-.001f||Time.time-began>=duration+.15f)BeginBlack();}
  void UpdateShot(float t){
   CurrentFrame=1+t*30;int shot=0;for(int i=0;i<data.cuts.Length;i++)if(CurrentFrame>=data.cuts[i].frame)shot=i;
   CurrentShot=shot;var source=Array.Find(shotCameras,c=>c.name==data.cuts[shot].camera);
   foreach(var camera in shotCameras)camera.enabled=false;
   if(source){source.aspect=16f/9;outputCamera.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);outputCamera.usePhysicalProperties=false;
    outputCamera.fieldOfView=source.usePhysicalProperties?source.GetGateFittedFieldOfView():source.fieldOfView;outputCamera.nearClipPlane=Mathf.Max(.008f,source.nearClipPlane);outputCamera.farClipPlane=Mathf.Max(1000,source.farClipPlane);
   }
   for(int i=0;i<visibility.Length;i++){bool hidden=false;foreach(var key in data.visibility[i].keys){if(CurrentFrame+.0001f<key.frame)break;hidden=key.hidden;}if(CurrentShot==6&&data.visibility[i].name.StartsWith("chr_Sonic_HD",StringComparison.Ordinal))hidden=true;foreach(var renderer in visibility[i])renderer.enabled=!hidden;}
   if(silver)silver.sharedMesh=shot==1?silverArmsMesh:silverFullMesh;
   bool pulse=CurrentFrame>=73&&CurrentFrame<91;
   if(psiFlash){psiFlash.transform.position=psiHand.position+(outputCamera.transform.position-psiHand.position).normalized*handGlowSurfaceOffset;if(pulse&&!activeFlash)psiFlash.Play(true);if(!pulse&&activeFlash)psiFlash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);activeFlash=pulse;}
   if(t>duration-blendSeconds&&gameplay){float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(duration-blendSeconds,duration,t));outputCamera.transform.position=Vector3.Lerp(outputCamera.transform.position,gameplay.transform.position,blend);outputCamera.transform.rotation=Quaternion.Slerp(outputCamera.transform.rotation,gameplay.transform.rotation,blend);outputCamera.fieldOfView=Mathf.Lerp(outputCamera.fieldOfView,gameplay.fieldOfView,blend);}
   FitView();
  }
  void FitView(){float aspect=(float)Screen.width/Mathf.Max(1,Screen.height),target=16f/9;view=aspect>target?new Rect((1-target/aspect)*.5f,0,target/aspect,1):new Rect(0,(1-aspect/target)*.5f,1,aspect/target);outputCamera.rect=view;
   if(bars==null||bars.Length!=4)return;
   void Set(int i,Vector2 min,Vector2 max){bars[i].anchorMin=min;bars[i].anchorMax=max;bars[i].offsetMin=bars[i].offsetMax=Vector2.zero;}
   Set(0,Vector2.zero,new Vector2(view.x,1));Set(1,new Vector2(view.xMax,0),Vector2.one);Set(2,new Vector2(view.x,0),new Vector2(view.xMax,view.y));Set(3,new Vector2(view.x,view.yMax),new Vector2(view.xMax,1));
  }
  void Ended(PlayableDirector ignored){if(IsRunning)BeginBlack();}
  void BeginBlack(){if(IsBlack)return;IsBlack=true;blackUntil=Time.unscaledTime+blackSeconds;if(blackout)blackout.SetActive(true);if(effects)effects.Stop();outputCamera.cullingMask=0;outputCamera.clearFlags=CameraClearFlags.SolidColor;outputCamera.backgroundColor=Color.black;outputCamera.rect=new Rect(0,0,1,1);}
  void Finish(){if(!IsRunning)return;Completed++;var callback=finished;Cancel();callback?.Invoke();}
  public void Cancel(){IsBlack=false;if(blackout)blackout.SetActive(false);IsRunning=false;finished=null;if(director){director.stopped-=Ended;director.Stop();}if(effects)effects.Stop();if(outputCamera)outputCamera.enabled=false;if(contentPivot)contentPivot.gameObject.SetActive(false);if(cinematicVolume)cinematicVolume.gameObject.SetActive(false);if(barsCanvas)barsCanvas.gameObject.SetActive(false);if(psiFlash)psiFlash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
  void OnDisable(){Cancel();}
 }
}

