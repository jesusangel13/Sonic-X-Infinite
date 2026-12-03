using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent] public sealed class SilverEncounterPresentation:MonoBehaviour {
  public SilverChaseBattle battle;public PlayableDirector director;public Camera cinematicCamera;public Transform shotRig;
  public SilverIntro3D sequence3D;public SilverIntroVideo video;public bool MusicReady => !IsRunning || !videoMode || video.Ready;
  public bool IsRunning {get;private set;}public int Completed {get;private set;}
  SilverPowerAudio powerAudio;bool powerEnabled;SurgeEngine.Source.Code.UI.PauseHandler pause;bool pauseEnabled;
  Renderer[] hiddenRenderers;bool[] rendererStates;Canvas hud;bool hudEnabled;
  CharacterBase player;Camera gameplay;bool videoMode,previousInput,previousCamera;RigidbodyConstraints constraints;Vector3 velocity,angular;float started;bool hadInvincible;int shot;
  public void Begin(CharacterBase value){Cancel();if(!value||(!sequence3D&&(!director||!cinematicCamera)))return;player=value;gameplay=value.Camera?value.Camera.GetCamera():Camera.main;if(!gameplay||gameplay==cinematicCamera)gameplay=Camera.main;
   constraints=player.Rigidbody.constraints;velocity=player.Rigidbody.linearVelocity;angular=player.Rigidbody.angularVelocity;player.Rigidbody.linearVelocity=Vector3.zero;player.Rigidbody.angularVelocity=Vector3.zero;player.Rigidbody.constraints=RigidbodyConstraints.FreezeAll;
   previousInput=player.Input.PlayerInput.inputIsActive;player.Input.PlayerInput.DeactivateInput();hadInvincible=player.Flags.HasFlag(FlagType.Invincible);if(!hadInvincible)player.Flags.AddFlag(FlagType.Invincible);
   if(gameplay)previousCamera=gameplay.enabled;IsRunning=true;started=Time.unscaledTime;if(sequence3D){
    powerAudio=battle.GetComponent<SilverPowerAudio>();powerEnabled=powerAudio&&powerAudio.enabled;if(powerEnabled)powerAudio.enabled=false;pause=FindAnyObjectByType<SurgeEngine.Source.Code.UI.PauseHandler>();pauseEnabled=pause&&pause.enabled;if(pauseEnabled)pause.enabled=false;
    var list=new System.Collections.Generic.List<Renderer>();list.AddRange(player.GetComponentsInChildren<Renderer>(true));if(battle.body)list.AddRange(battle.body.GetComponentsInChildren<Renderer>(true));hiddenRenderers=list.ToArray();rendererStates=new bool[hiddenRenderers.Length];for(int i=0;i<hiddenRenderers.Length;i++){rendererStates[i]=hiddenRenderers[i].forceRenderingOff;hiddenRenderers[i].forceRenderingOff=true;}
    var stageHud=FindAnyObjectByType<SurgeEngine.Source.Code.Core.Character.HUD.CharacterStageHUD>();hud=stageHud?stageHud.GetComponent<Canvas>():null;if(hud){hudEnabled=hud.enabled;hud.enabled=false;}if(gameplay)gameplay.enabled=false;
    sequence3D.Begin(player,()=>{var released=player;Completed++;Restore();if(released&&!released.Life.IsDead&&battle&&battle.chaseRun)battle.chaseRun.BeginRunning(released);});return;
   }if(video&&video.isActiveAndEnabled&&video.clip){videoMode=true;video.Begin(()=>{Completed++;Restore();},BeginTimeline);return;}BeginTimeline();
  }
  void BeginTimeline(){videoMode=false;if(!director||!cinematicCamera||!player){Restore();return;}if(gameplay){cinematicCamera.fieldOfView=48;gameplay.enabled=false;}
   shotRig.SetPositionAndRotation(player.transform.position,Quaternion.LookRotation(Vector3.ProjectOnPlane(player.transform.forward,Vector3.up).normalized));
   cinematicCamera.enabled=true;IsRunning=true;started=Time.unscaledTime;shot=-1;director.time=0;director.stopped+=Finished;director.Play();
  }
  void LateUpdate(){if(!IsRunning)return;if(!player||player.Life.IsDead){Cancel();return;}if(sequence3D&&sequence3D.IsRunning)return;if(videoMode)return;float t=(float)director.time;int next=t<2.6f?0:t<5.7f?1:2;if(next!=shot){shot=next;if(battle)battle.PlayPresentationAction(next==0?"sv_warp_appear":next==1?"sv_talk_boast":"sv_blast_charge_s");}
   Vector3 focus=shot==0?player.transform.position+Vector3.up*.9f:battle.transform.position+Vector3.up*.9f;cinematicCamera.transform.rotation=Quaternion.LookRotation(focus-cinematicCamera.transform.position,Vector3.up);
   if(t>7.5f&&gameplay){float u=Mathf.SmoothStep(0,1,(t-7.5f));cinematicCamera.transform.position=Vector3.Lerp(cinematicCamera.transform.position,gameplay.transform.position,u);cinematicCamera.transform.rotation=Quaternion.Slerp(cinematicCamera.transform.rotation,gameplay.transform.rotation,u);cinematicCamera.fieldOfView=Mathf.Lerp(48,gameplay.fieldOfView,u);}
   if(Time.unscaledTime-started>12)Cancel();
  }
  void Finished(PlayableDirector d){Completed++;Restore();}
  public void Cancel(){if(sequence3D)sequence3D.Cancel();if(video)video.Stop();if(director){director.stopped-=Finished;if(director.state==PlayState.Playing)director.Stop();}Restore();}
  void Restore(){if(powerAudio&&powerEnabled)powerAudio.enabled=true;powerAudio=null;if(pause&&pauseEnabled)pause.enabled=true;pause=null;if(sequence3D)sequence3D.Cancel();if(hiddenRenderers!=null){for(int i=0;i<hiddenRenderers.Length;i++)if(hiddenRenderers[i])hiddenRenderers[i].forceRenderingOff=rendererStates[i];hiddenRenderers=null;rendererStates=null;}if(hud)hud.enabled=hudEnabled;hud=null;if(video)video.Stop();if(director)director.stopped-=Finished;if(cinematicCamera)cinematicCamera.enabled=false;if(gameplay)gameplay.enabled=previousCamera;
   if(player&&IsRunning){player.Rigidbody.constraints=constraints;player.Rigidbody.linearVelocity=velocity;player.Rigidbody.angularVelocity=angular;if(!hadInvincible)player.Flags.RemoveFlag(FlagType.Invincible);if(previousInput)player.Input.PlayerInput.ActivateInput();player.StateMachine.GetState(out FBoost boost);if(boost!=null)boost.BoostEnergy=boost.MaxBoostEnergy;}
   IsRunning=false;videoMode=false;player=null;gameplay=null;
  }
  void OnDisable(){Cancel();}
 }
}




