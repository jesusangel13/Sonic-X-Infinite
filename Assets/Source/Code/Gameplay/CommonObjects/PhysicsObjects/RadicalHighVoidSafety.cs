using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;
namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
 // Below every authored driveable surface, including the lowest alternate route.
 public sealed class RadicalHighVoidSafety : MonoBehaviour
 {
  public float deathHeight=-3;
  private CharacterBase player;
  private void Start()
  {
   player=FindAnyObjectByType<CharacterBase>();
   if(player)player.Rigidbody.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
   // The engine creates its loading UI at runtime, rather than storing it in this scene.
   foreach(var screen in FindObjectsByType<SurgeEngine.Source.Code.UI.PointMarkerLoadingScreen>(FindObjectsInactive.Include,FindObjectsSortMode.None))
    screen.restartAtInitialSpawn=true;
  }
  private void FixedUpdate(){if(player&&player.StateMachine!=null&&!player.Life.IsDead&&player.Rigidbody.position.y<deathHeight&&player.Rigidbody.linearVelocity.y<0)player.Life.DieFromFall();}
 }
}
