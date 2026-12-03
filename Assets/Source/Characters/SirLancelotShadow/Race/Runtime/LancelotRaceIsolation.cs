using System.Collections.Generic;
using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
namespace SirLancelotShadow.Boss {
 // Encounter-owned snapshots. Original traffic prefabs and global systems remain intact.
 public sealed class LancelotRaceIsolation:MonoBehaviour {
  readonly List<Behaviour> directors=new();readonly List<GameObject> actors=new();
  public bool Active{get;private set;} public int RetiredCount=>actors.Count;
  public void Begin(){
   if(Active)return;Active=true;
   foreach(var b in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
    if(b is RadicalHighEncounterDirector||b is RadicalHighBuildingEvent){if(b.enabled){directors.Add(b);b.enabled=false;b.StopAllCoroutines();}}
   }
   foreach(var b in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
    bool vehicle=b is RadicalHighTrafficAgent||b is RadicalHighAirEncounter||b is RadicalHighHelicopterMotion||b is RadicalHighArcadeHazard||b is SurgeEngine.Source.Code.Gameplay.Enemy.Base.EnemyBase;
    if(!vehicle||!b.gameObject.activeSelf||actors.Contains(b.gameObject))continue;
    actors.Add(b.gameObject);b.gameObject.SetActive(false);
   }
  }
  public void Restore(){if(!Active)return;Active=false;foreach(var a in actors)if(a)a.SetActive(true);actors.Clear();foreach(var b in directors)if(b)b.enabled=true;directors.Clear();}
  void OnDestroy(){Restore();}
 }
}
