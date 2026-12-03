using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE=FMOD.Studio.STOP_MODE;
namespace SirLancelotShadow.Boss {
 // References are copied from Sonic's existing BoostSound component by the Editor setup.
 public sealed class LancelotRaceBoostAudio:MonoBehaviour {
  public EventReference startEvent,loopEvent;
  EventInstance start,loop;bool initialized,playing;
  public bool Playing=>playing;
  public void SetActive(bool active){
   if(active==playing)return;
   if(!initialized){if(startEvent.IsNull||loopEvent.IsNull)return;start=RuntimeManager.CreateInstance(startEvent);loop=RuntimeManager.CreateInstance(loopEvent);initialized=true;}
   playing=active;
   if(active){start.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));loop.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));start.start();loop.start();}
   else{start.stop(STOP_MODE.ALLOWFADEOUT);loop.stop(STOP_MODE.ALLOWFADEOUT);}
  }
  void LateUpdate(){if(initialized&&playing)loop.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));}
  void OnDisable(){SetActive(false);}
  void OnDestroy(){if(initialized){start.stop(STOP_MODE.IMMEDIATE);loop.stop(STOP_MODE.IMMEDIATE);start.release();loop.release();}}
 }
}
