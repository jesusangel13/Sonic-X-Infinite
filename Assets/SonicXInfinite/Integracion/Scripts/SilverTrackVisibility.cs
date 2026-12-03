using UnityEngine;

namespace SonicXInfinite.Integracion
{
 public sealed class SilverTrackVisibility:MonoBehaviour
 {
  public float distance=200;Transform[] vehicles;float timer;
  void Start(){vehicles=new Transform[transform.childCount];for(int i=0;i<vehicles.Length;i++)vehicles[i]=transform.GetChild(i);}
  void Update(){timer-=Time.deltaTime;if(timer>0)return;timer=.4f;var camera=Camera.main;if(!camera)return;float squared=distance*distance;foreach(var car in vehicles)if(car){var breakable=car.GetComponent<SilverBoostBreakable>();if(breakable&&breakable.Broken)continue;bool visible=(car.position-camera.transform.position).sqrMagnitude<squared;if(car.gameObject.activeSelf!=visible)car.gameObject.SetActive(visible);}}
 }
}

