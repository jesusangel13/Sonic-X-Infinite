using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;
namespace SonicXInfinite.Integracion {
 public sealed class SilverBoostBreakable:MonoBehaviour,IDamageable {
  public bool Broken {get;private set;}public static int Breaks {get;private set;}Transform visual;Vector3 position,scale;Quaternion rotation;Collider[] colliders;float elapsed;Vector3 force;
  void Awake(){visual=transform.childCount>0?transform.GetChild(0):null;if(visual){position=visual.localPosition;rotation=visual.localRotation;scale=visual.localScale;}colliders=GetComponentsInChildren<Collider>(true);}
  public static bool IsBoosting(CharacterBase player)=>player&&player.StateMachine.GetState(out FBoost boost)&&boost.Active;
  public void TakeDamage(Component sender){var player=sender as CharacterBase;if(Broken||!IsBoosting(player))return;Broken=true;Breaks++;elapsed=0;force=player.Rigidbody.linearVelocity*.25f+Vector3.up*5;foreach(var c in colliders)if(c)c.enabled=false;}
  void Update(){if(!Broken)return;elapsed+=Time.deltaTime;if(visual){visual.position+=force*Time.deltaTime;visual.Rotate(120*Time.deltaTime,80*Time.deltaTime,0,Space.World);visual.localScale=scale*Mathf.Clamp01(1-elapsed/.5f);}if(elapsed>.5f)gameObject.SetActive(false);}
  public void ResetVehicle(){Broken=false;elapsed=0;if(visual){visual.localPosition=position;visual.localRotation=rotation;visual.localScale=scale;}foreach(var c in colliders)if(c)c.enabled=true;}
 }

}

