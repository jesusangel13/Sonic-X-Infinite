using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects {
 [RequireComponent(typeof(AudioListener)),DisallowMultipleComponent]
 public sealed class RadicalHighListenerFollow:MonoBehaviour {
  private CharacterBase player;
  private void LateUpdate(){if(!player)player=FindAnyObjectByType<CharacterBase>();if(player)transform.SetPositionAndRotation(player.transform.position+Vector3.up*.5f,player.transform.rotation);}
 }
}
