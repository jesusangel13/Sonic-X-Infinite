using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
namespace SonicXInfinite.Integracion
{
    public sealed class RadicalNativeSpring : Spring
    {
        CharacterBase last;float next;
        public override void OnEnter(Collider other,CharacterBase player)
        {
            if(last==player&&Time.time<next)return;
            if(player.StateMachine.CurrentState is FStateSpring state&&state.SpringObject==this)return;
            last=player;next=Time.time+.12f;base.OnEnter(other,player);
        }
    }
}
