using UnityEngine;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent] public sealed class SilverPowerAudio:MonoBehaviour {
  public SilverChaseBattle battle;public AudioSource oneShot,sustain;public AudioClip cutter,teleport,landing;public AudioClip charge,hover,launch,platforms,impact,recover,meteor,finish;
  public int CuesPlayed {get;private set;}float target;bool wasGrounded;SilverChaseBattle.BattleState previous;
  void OnEnable(){if(battle){battle.StateChanged+=Changed;battle.Released+=Release;battle.GroundImpact+=Landed;}}
  void Changed(SilverChaseBattle.BattleState state){target=state==SilverChaseBattle.BattleState.Telegraph||state==SilverChaseBattle.BattleState.Throw||state==SilverChaseBattle.BattleState.Platforms ? .13f : 0;AudioClip cue=state switch{SilverChaseBattle.BattleState.TeleportStart=>teleport,SilverChaseBattle.BattleState.Introduction=>charge,SilverChaseBattle.BattleState.Telegraph=>battle.RemainingHits==1?meteor:charge,SilverChaseBattle.BattleState.Throw=>null,SilverChaseBattle.BattleState.Platforms=>platforms,SilverChaseBattle.BattleState.Hit=>impact,SilverChaseBattle.BattleState.Defeated=>finish,_=>null};if(state==SilverChaseBattle.BattleState.Pursuit&&previous==SilverChaseBattle.BattleState.Hit)cue=recover;if(state==SilverChaseBattle.BattleState.Waiting){if(oneShot)oneShot.Stop();if(sustain){sustain.Stop();sustain.volume=0;}}if(cue&&oneShot){oneShot.Stop();oneShot.PlayOneShot(cue,.38f);CuesPlayed++;}previous=state;}
  void Release(){if(oneShot&&launch){oneShot.PlayOneShot(battle.CutterAttack&&cutter?cutter:launch,.32f);CuesPlayed++;}}
  void Landed(){if(oneShot&&landing){oneShot.PlayOneShot(landing,.24f);CuesPlayed++;}}
  void Update(){if(!sustain)return;sustain.volume=Mathf.MoveTowards(sustain.volume,target,Time.unscaledDeltaTime*.6f);if(sustain.volume>.001f&&!sustain.isPlaying){sustain.clip=hover;sustain.loop=true;sustain.Play();}if(sustain.volume<=.001f&&sustain.isPlaying)sustain.Stop();}
  void OnDisable(){if(battle){battle.StateChanged-=Changed;battle.Released-=Release;battle.GroundImpact-=Landed;}if(oneShot)oneShot.Stop();if(sustain)sustain.Stop();target=0;}
 }
}

