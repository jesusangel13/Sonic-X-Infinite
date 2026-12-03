using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using SurgeEngine.Source.Code.UI;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.HUD;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
namespace SirLancelotShadow.Boss {
 // Reuses Surge button enums, device-specific sprites and the current PlayerInput action instance.
 public sealed class LancelotRaceQTE:MonoBehaviour {
  public LancelotRaceController race;public GameObject panel;public TMP_Text title;public Image bar;public Image[] icons;
  public List<QTEButtonSprites> deviceSprites=new();
  public float secondsPerButton=1.6f,previewSeconds=1.2f,earlyBuffer=.18f;
  public QTESequence sequence=new();public int Index{get;private set;}public bool Active{get;private set;}public float Remaining{get;private set;}
  float age,window,feedbackUntil;string feedback;float previousScale;bool previousListenerPause,previousBusPause,paused;Vector3 velocity,angular;
  PauseHandler pauseHandler;bool pauseEnabled;FMOD.Studio.Bus audioBus;
  readonly Dictionary<Animator,AnimatorUpdateMode> animatorModes=new();
  readonly Dictionary<ParticleSystem,bool> particleModes=new();
  public bool Frozen=>paused;
  ButtonType? buffered;bool held,wasEnabled,wasKinematic,ownProtection;
  InputAction[] boundActions;bool? pendingResult;
  public bool InputBound=>boundActions!=null;
  void BindInput(){UnbindInput();var actions=race.boss.Player.Input.PlayerInput.actions;boundActions=new[]{actions["AAction"],actions["BAction"],actions["XAction"],actions["YAction"],actions["Bumper"]};foreach(var action in boundActions)action.performed+=ReadInput;}
  void UnbindInput(){if(boundActions==null)return;foreach(var action in boundActions)action.performed-=ReadInput;boundActions=null;}
  void ReadInput(InputAction.CallbackContext context){if(!Active)return;switch(context.action.name){case "AAction":Press(ButtonType.A);break;case "BAction":Press(ButtonType.B);break;case "XAction":Press(ButtonType.X);break;case "YAction":Press(ButtonType.Y);break;case "Bumper":float x=context.ReadValue<Vector2>().x;if(Mathf.Abs(x)>.5f)Press(x<0?ButtonType.LB:ButtonType.RB);break;}}
  public void Begin(){
   if(held||paused)Hide();else UnbindInput();pendingResult=null;sequence.buttons=new List<QTEButton>{new(ButtonType.RB),new(ButtonType.RB),new(ButtonType.X),new(ButtonType.X),new(ButtonType.Y)};
   sequence.time=secondsPerButton;Index=0;age=-.4f;window=0;buffered=null;Active=true;Remaining=secondsPerButton;
   Protect();panel.SetActive(false);feedback=null;
  }
  void Freeze(){
   var shadow=race.boss.appearance.animator;
   if(shadow.layerCount>1){shadow.SetLayerWeight(1,1);shadow.Play("Doom Upper Body.Lanzamiento original",1,.2f);shadow.Update(0);}
   var p=race.boss.Player;wasEnabled=p.enabled;wasKinematic=p.Rigidbody.isKinematic;velocity=p.Rigidbody.linearVelocity;angular=p.Rigidbody.angularVelocity;
   held=true;p.enabled=false;p.Rigidbody.isKinematic=true;p.Flags.AddFlag(FlagType.OutOfControl);
   pauseHandler=FindAnyObjectByType<PauseHandler>();pauseEnabled=pauseHandler&&pauseHandler.enabled;if(pauseEnabled)pauseHandler.enabled=false;
   animatorModes.Clear();foreach(var a in FindObjectsByType<Animator>()){animatorModes[a]=a.updateMode;a.updateMode=AnimatorUpdateMode.Normal;}
   particleModes.Clear();foreach(var ps in FindObjectsByType<ParticleSystem>()){var main=ps.main;particleModes[ps]=main.useUnscaledTime;main.useUnscaledTime=false;}
   previousScale=Time.timeScale;previousListenerPause=AudioListener.pause;audioBus=FMODUnity.RuntimeManager.GetBus("bus:/");audioBus.getPaused(out previousBusPause);
   paused=true;Time.timeScale=0;AudioListener.pause=true;audioBus.setPaused(true);
   BindInput();panel.SetActive(true);Refresh();
  }
  void Protect(){var p=race.boss.Player;ownProtection=!p.Flags.HasFlag(FlagType.Invincible);p.Flags.AddFlag(new Flag(FlagType.Invincible,previewSeconds+sequence.buttons.Count*secondsPerButton+3));}
  public void Tick(float dt){
   // Finish outside InputSystem.performed dispatch: changing PlayerInput there can
   // invalidate native map listeners while Unity is still iterating them.
   if(pendingResult.HasValue){bool result=pendingResult.Value;pendingResult=null;race.ResolveQTE(result);return;}
   if(!Active)return;
   if(age<0){age+=dt;race.PrepareFinale(dt);if(age>=0)Freeze();return;}
   age+=dt;
   if(age<previewSeconds){title.text="¡PREPÁRATE PARA EL ATAQUE FINAL!";return;}
   if(buffered.HasValue){var b=buffered.Value;buffered=null;Press(b);if(!Active)return;}
   window+=dt;Remaining=secondsPerButton-window;bar.fillAmount=Mathf.Clamp01(Remaining/secondsPerButton);title.text=Time.unscaledTime<feedbackUntil?feedback:"¡CONTRAATACA! · "+(Index+1)+" / "+sequence.buttons.Count+" · "+Mathf.Max(0,Remaining).ToString("0.0")+" s";

   if(Remaining<=0)race.ResolveQTE(false);Refresh();
  }
  public void Press(ButtonType b){if(!Active||!paused)return;if(age<previewSeconds){if(age>=previewSeconds-earlyBuffer)buffered=b;return;}if(b!=sequence.buttons[Index].type){window+=.22f;feedback="¡BOTÓN INCORRECTO!";feedbackUntil=Time.unscaledTime+.3f;return;}Index++;window=0;feedback="¡BIEN!";feedbackUntil=Time.unscaledTime+.2f;if(Index>=sequence.buttons.Count){Active=false;pendingResult=true;return;}Refresh();}
  void Refresh(){var device=race.boss.Player.Input.Device;var sprites=deviceSprites.Find(s=>s.device==device);for(int i=0;i<icons.Length;i++){icons[i].sprite=sprites.GetSprite(sequence.buttons[i].type);icons[i].color=i<Index?new Color(.3f,1,.6f,.5f):i==Index?Color.white:new Color(.65f,.65f,.8f);}}
  public void Hide(){
   UnbindInput();Active=false;pendingResult=null;
   if(paused){
    Time.timeScale=previousScale;AudioListener.pause=previousListenerPause;audioBus.setPaused(previousBusPause);paused=false;
    foreach(var pair in animatorModes)if(pair.Key)pair.Key.updateMode=pair.Value;animatorModes.Clear();
    foreach(var pair in particleModes)if(pair.Key){var main=pair.Key.main;main.useUnscaledTime=pair.Value;}particleModes.Clear();
    if(pauseHandler&&pauseEnabled)pauseHandler.enabled=true;pauseHandler=null;
   }
   if(race&&race.boss&&race.boss.Player){var p=race.boss.Player;
    if(race.boss.appearance.animator.layerCount>1)race.boss.appearance.animator.SetLayerWeight(1,0);
    if(held){p.Flags.RemoveFlag(FlagType.OutOfControl);p.enabled=wasEnabled;p.Rigidbody.isKinematic=wasKinematic;
     if(!wasKinematic){p.Rigidbody.linearVelocity=velocity;p.Rigidbody.angularVelocity=angular;}held=false;}
    if(ownProtection){p.Flags.RemoveFlag(FlagType.Invincible);ownProtection=false;}
    if(p.StateMachine.GetState(out FBoost boost))boost.Active=false;
   }
   if(panel)panel.SetActive(false);
  }
  void OnDisable(){Hide();}
  void OnDestroy(){Hide();}
 }
}
