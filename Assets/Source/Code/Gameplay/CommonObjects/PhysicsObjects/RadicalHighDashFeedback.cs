using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects {
 [DisallowMultipleComponent] public sealed class RadicalHighDashFeedback:MonoBehaviour {
  public AudioSource sound;public ParticleSystem flash;private float next;public int Activations{get;private set;}
  private void OnEnable(){ObjectEvents.OnObjectTriggered+=Triggered;}
  private void OnDisable(){ObjectEvents.OnObjectTriggered-=Triggered;}
  private void Triggered(StageObject obj){if(obj.gameObject!=gameObject||Time.time<next)return;next=Time.time+.5f;Activations++;if(sound)sound.Play();if(flash)flash.Play();}
 }
}
