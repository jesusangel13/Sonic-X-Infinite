using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects {
 [DisallowMultipleComponent,RequireComponent(typeof(AudioSource))]
 public sealed class RadicalHighStageMusic : MonoBehaviour {
  [Range(.2f,3f)] public float fadeSeconds=1.2f;
  private AudioSource source;private float initialVolume,elapsed;private bool finishing;
  private void Awake(){source=GetComponent<AudioSource>();initialVolume=source.volume;}
  private void OnEnable(){finishing=false;elapsed=0;if(source){source.volume=initialVolume;source.loop=true;}}
  private static void EndPursuit()
  {
   foreach(var d in FindObjectsByType<RadicalHighEncounterDirector>(FindObjectsSortMode.None))d.enabled=false;
   foreach(var h in FindObjectsByType<RadicalHighArcadeHazard>(FindObjectsSortMode.None))h.gameObject.SetActive(false);
   foreach(var fx in FindObjectsByType<RadicalHighBuildingEvent>(FindObjectsSortMode.None))fx.gameObject.SetActive(false);
   foreach(var c in FindObjectsByType<RadicalHighTrafficAgent>(FindObjectsSortMode.None))c.gameObject.SetActive(false);
   foreach(var a in FindObjectsByType<RadicalHighAirEncounter>(FindObjectsSortMode.None))a.gameObject.SetActive(false);
  }
  private void Update(){if(!source||!Stage.Instance)return;if(!finishing&&Stage.Instance.Data.State==StageState.Goal){finishing=true;elapsed=0;EndPursuit();}
   if(!finishing)return;elapsed+=Time.unscaledDeltaTime;source.volume=initialVolume*(1-Mathf.Clamp01(elapsed/fadeSeconds));if(elapsed>=fadeSeconds&&source.isPlaying)source.Stop();}
 }
}

