using SurgeEngine.Source.Code.Gameplay.CommonObjects.CameraObjects;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    // A small, shadow-free moonlight fill only while this loop's camera owns the shot.
    // Keeps the blue character readable against the unlit underside of the road.
    public sealed class RadicalLoopVisibilityLight : MonoBehaviour
    {
        public RadicalLoopCamera owner;
        public Light fixture;
        void LateUpdate()
        {
            if(!fixture)return;
            var player=owner?owner.Player:null;
            fixture.enabled=player&&!player.Life.IsDead;
            if(player)fixture.transform.position=owner.Focus(player)+player.Kinematics.Normal*3+owner.viewDirection.normalized*2;
        }
        void OnDisable(){if(fixture)fixture.enabled=false;}
    }
}
