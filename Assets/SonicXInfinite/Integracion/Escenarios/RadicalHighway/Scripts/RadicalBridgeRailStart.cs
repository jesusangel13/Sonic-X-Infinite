using UnityEngine;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility.Rails;
using SurgeEngine.Source.Code.Infrastructure.Config.Sonic;
namespace SonicXInfinite.Integracion
{
    // Enter the existing grind state once at level start. Rail traversal, controls,
    // effects and leaving the rail are handled by Surge, including retry/reload.
    public sealed class RadicalBridgeRailStart : MonoBehaviour
    {
        public Rail rail;
        public ChangeVolumeCamera introCamera;
        public bool Began {get;private set;}
        public float InitialSpeed {get;private set;}
        CharacterBase player;
        void LateUpdate()
        {
            if(Began||!rail||rail.Data==null)return;
            if(!player)player=FindAnyObjectByType<CharacterBase>();
            if(!player||player.Life.IsDead||player.StateMachine.CurrentState==null)return;
            if(Time.timeSinceLevelLoad>5||Vector3.Distance(player.transform.position,rail.Data.Evaluate(0).Position)>8){enabled=false;return;}
            var sample=rail.Data.Evaluate(0);
            float speed=player.Config.maxSpeed;
            player.TryGetConfig<BoostConfig>(out var boost);if(boost)speed=boost.StartSpeed;
            player.Rigidbody.linearVelocity=sample.Tangent*speed;
            if(!rail.TryAttachToRail(player))return;
            player.Input.enabled=true;player.Rigidbody.linearVelocity=sample.Tangent*speed;
            InitialSpeed=speed;Began=true;
            if(introCamera)player.Camera.StateMachine.RegisterVolume(introCamera);
            player.StateMachine.OnStateAssign+=OnState;
        }
        void OnState(SurgeEngine.Source.Code.Core.StateMachine.Base.FState state)
        {
            if(state is not FStateGrind&&state is not FStateGrindSquat&&state is not FStateRailSwitch)Release();
        }
        void Release()
        {
            if(!player)return;
            if(player.StateMachine!=null)player.StateMachine.OnStateAssign-=OnState;
            if(introCamera&&player.Camera&&player.Camera.StateMachine!=null)player.Camera.StateMachine.UnregisterVolume(introCamera);
        }
        void OnDisable()=>Release();
    }
}
