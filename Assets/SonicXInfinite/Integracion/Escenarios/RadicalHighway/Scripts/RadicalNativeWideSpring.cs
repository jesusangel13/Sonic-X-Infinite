using SurgeEngine.Source.Code.Gameplay.CommonObjects.Mobility;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    // Retain Surge wide-spring launch in world up; native ramp tilt is visual.
    // The existing Surge spring state, particles, audio and control lock still own launch.
    public sealed class RadicalNativeWideSpring : WideSpring
    {
        public override Vector3 Direction => Vector3.up;
    }
}
