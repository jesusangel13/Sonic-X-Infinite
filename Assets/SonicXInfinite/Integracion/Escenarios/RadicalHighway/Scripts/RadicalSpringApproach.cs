using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    // A short approach zone lets Surge launch before the native ramp's solid lip.
    public sealed class RadicalSpringApproach : MonoBehaviour
    {
        public Spring spring;
        CharacterBase lastPlayer;
        float nextContact;
        void OnTriggerEnter(Collider other)
        {
            if(!spring||!other.TryGetComponent<CharacterBase>(out var player))return;
            if(player==lastPlayer&&Time.time<nextContact)return;
            lastPlayer=player;nextContact=Time.time+.12f;spring.OnEnter(other,player);
        }
    }
}
