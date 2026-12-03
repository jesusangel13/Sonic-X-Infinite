using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
namespace SonicXInfinite.Integracion
{
    // Resolve only this scene's road contact before the legacy stomp penetration pass.
    [DefaultExecutionOrder(-200)]
    public sealed class RadicalStompGroundSweep : MonoBehaviour
    {
        public Collider[] roads=System.Array.Empty<Collider>();
        CharacterBase player;
        public int Landings {get;private set;}
        void FixedUpdate()
        {
            if(!player)player=FindAnyObjectByType<CharacterBase>();
            if(!player||player.StateMachine.CurrentState is not FStateStomp)return;
            var body=player.Rigidbody;if(body.linearVelocity.y>0)return;
            // Original StompConfig speed is 35; use its next-step maximum, not a long rescue ray.
            player.TryGetConfig<SurgeEngine.Source.Code.Infrastructure.Config.Sonic.StompConfig>(out var config);
            float speed=config?config.speed*1.25f:Mathf.Abs(body.linearVelocity.y);
            float length=1.2f+Mathf.Max(speed,-body.linearVelocity.y)*Time.fixedDeltaTime;
            var ray=new Ray(body.position+Vector3.up*.2f,Vector3.down);
            bool found=false;RaycastHit closest=default;
            foreach(var road in roads)
                if(road&&road.enabled&&road.gameObject.activeInHierarchy&&road.Raycast(ray,out var hit,length)&&hit.normal.y>.25f&&(!found||hit.distance<closest.distance)){closest=hit;found=true;}
            if(!found)return;
            player.Kinematics.Point=closest.point;player.Kinematics.Normal=Vector3.up;
            body.position=closest.point+Vector3.up;body.linearVelocity=Vector3.zero;
            player.StateMachine.SetState<FStateStompLand>();Landings++;
        }
    }
}
