using UnityEngine;
namespace SonicXInfinite.Integracion {
 [DisallowMultipleComponent] public sealed class SilverTeleportEffects:MonoBehaviour {
  public SilverChaseBattle battle;public Material material;ParticleSystem flash;Light glow;float fade;
  void OnEnable(){if(battle)battle.TeleportFlash+=Emit;}
  void Start(){var go=new GameObject("Silver warp motes");go.transform.SetParent(transform,false);flash=go.AddComponent<ParticleSystem>();flash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=flash.main;main.playOnAwake=false;main.loop=false;main.startLifetime=new ParticleSystem.MinMaxCurve(.16f,.38f);main.startSpeed=new ParticleSystem.MinMaxCurve(.4f,1.7f);main.startSize=new ParticleSystem.MinMaxCurve(.06f,.16f);main.startColor=new Color(.2f,1,.8f,.9f);main.maxParticles=64;main.simulationSpace=ParticleSystemSimulationSpace.World;var emission=flash.emission;emission.enabled=false;var shape=flash.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.45f;var size=flash.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.3f),new Keyframe(.2f,1),new Keyframe(1,0)));var renderer=go.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;glow=go.AddComponent<Light>();glow.color=new Color(.12f,1,.75f);glow.range=3;glow.intensity=0;}
  void Emit(Vector3 point,bool appear){if(!flash)return;flash.transform.position=point;flash.Emit(appear?26:18);fade=.2f;}
  void Update(){if(!glow)return;fade=Mathf.Max(0,fade-Time.deltaTime);glow.intensity=fade*8;}
  void OnDisable(){if(battle)battle.TeleportFlash-=Emit;if(flash)flash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(glow)glow.intensity=0;}
 }
}
