using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
namespace SonicXInfinite.Integracion
{
    public sealed class RadicalNativeDashRing : DashRing
    {
        CharacterBase last;float next;
        public int Contacts {get;private set;}
        public override void OnEnter(Collider collider,CharacterBase player)
        {
            if(last==player&&Time.time<next)return;
            last=player;next=Time.time+1f;Contacts++;
            base.OnEnter(collider,player);
            Vector3 direction=-transform.forward;player.Rigidbody.rotation=Quaternion.LookRotation(direction,Mathf.Abs(direction.y)>.95f?Vector3.forward:Vector3.up);
            GetComponent<RadicalHomingDashRing>()?.Consumed(player);
        }
    }
}


