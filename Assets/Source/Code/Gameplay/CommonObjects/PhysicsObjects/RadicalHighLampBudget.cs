using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects {
 public sealed class RadicalHighLampBudget:MonoBehaviour {
  public Light[] lamps;[Range(8,48)]public int maximumActive=24;public float activeDistance=95;private CharacterBase player;private float next;
  private void Start(){player=FindAnyObjectByType<CharacterBase>();}
  private void Update(){if(!player||Time.unscaledTime<next||lamps==null)return;next=Time.unscaledTime+.3f;var at=player.transform.position;int count=0;
   // Stable distance bands avoid a sort/allocation on every frame.
   foreach(var l in lamps)if(l)l.enabled=false;
   for(int band=0;band<3&&count<maximumActive;band++){float min=band*activeDistance/3,max=(band+1)*activeDistance/3;foreach(var l in lamps){if(!l||count>=maximumActive)continue;float d=(l.transform.position-at).sqrMagnitude;if(d>=min*min&&d<max*max){l.enabled=true;count++;}}}
  }
 }
}
