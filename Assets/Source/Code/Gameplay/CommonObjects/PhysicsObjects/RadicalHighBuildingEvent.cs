using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
 // Pooled environmental spectacle: no collider, force, player damage or geometry changes.
 public sealed class RadicalHighBuildingEvent:MonoBehaviour
 {
  public ParticleSystem fire,smoke,sparks,core;public Light flash;public AudioSource blast,fallAudio,fireAudio;public Transform fallingOrb;
  private Renderer smokeRenderer;private MaterialPropertyBlock smokeTint;private Vector3 origin,impact;private float age;private bool exploded;
  public bool Exploded=>exploded;public Vector3 Impact=>impact;
  public void Launch(Vector3 from,Vector3 destination){origin=from;impact=destination;age=0;exploded=false;transform.position=destination;gameObject.SetActive(true);foreach(var p in new[]{fire,smoke,sparks,core})if(p)p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(smokeRenderer){smokeTint.Clear();smokeRenderer.SetPropertyBlock(smokeTint);}fallingOrb.gameObject.SetActive(true);fallingOrb.position=from;if(fallAudio)fallAudio.Play();}
  private void Update()
  {
   age+=Time.deltaTime;
   if(age<.9f){fallingOrb.position=Vector3.Lerp(origin,impact,age/.9f);return;}
   if(!exploded){exploded=true;fallingOrb.gameObject.SetActive(false);fire.Play();smoke.Play();if(sparks)sparks.Play();if(core)core.Play();blast.Play();if(fireAudio)fireAudio.Play();}
   flash.intensity=age<1.3f?700*Mathf.Max(0,1-(age-.9f)/.4f):0;
   if(fireAudio)fireAudio.volume=.12f*Mathf.Clamp01((7-age)/3);
   if(age>6.5f){if(!smokeRenderer)smokeRenderer=smoke.GetComponent<Renderer>();smokeTint??=new MaterialPropertyBlock();smokeTint.SetColor("_BaseColor",new Color(.11f,.13f,.16f,.42f*Mathf.Clamp01((11.5f-age)/5)));smokeRenderer.SetPropertyBlock(smokeTint);}if(age>11.5f)gameObject.SetActive(false);
  }
  private void OnDisable(){if(flash)flash.intensity=0;if(blast)blast.Stop();if(fallAudio)fallAudio.Stop();if(fireAudio)fireAudio.Stop();}
 }
}

