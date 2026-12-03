using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;

namespace SonicXInfinite.Integracion
{
 [DisallowMultipleComponent]
 public sealed class SilverBattleMusic:MonoBehaviour
 {
  public SilverChaseBattle battle;public AudioSource source;[Range(0,1)]public float volume=.55f;
  public int Starts {get;private set;}public bool Playing=>source&&source.isPlaying;
  FMOD.Studio.EventInstance stageEvent;bool captured,wasPaused,requested;float gain;
  void Awake(){if(source){source.playOnAwake=false;source.loop=true;source.spatialBlend=0;source.Stop();source.volume=0;}}
  void Update(){
   if(!battle||!source||!source.clip)return;
   bool active=battle.State!=SilverChaseBattle.BattleState.Waiting&&battle.State!=SilverChaseBattle.BattleState.Defeated;
   if(battle.presentation&&!battle.presentation.MusicReady)active=false;
   if(Stage.Instance&&Stage.Instance.Data.State==StageState.Goal)active=false;
   if(active){
    if(!captured&&Stage.Instance&&Stage.Instance.BackgroundMusicEmitter){stageEvent=Stage.Instance.BackgroundMusicEmitter.EventInstance;if(stageEvent.isValid()){stageEvent.getPaused(out wasPaused);stageEvent.setPaused(true);captured=true;}}
    if(!requested){requested=true;source.volume=0;source.Play();Starts++;}
   }else requested=false;
   gain=Mathf.MoveTowards(gain,active?1:0,Time.unscaledDeltaTime/.5f);source.volume=volume*gain;
   if(!active&&gain<=0&&source.isPlaying)source.Stop();
  }
  void OnDisable(){if(source)source.Stop();if(captured&&stageEvent.isValid())stageEvent.setPaused(wasPaused);captured=false;requested=false;gain=0;}
 }
}

