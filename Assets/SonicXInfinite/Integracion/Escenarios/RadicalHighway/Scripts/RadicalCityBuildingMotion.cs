using System;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    /// <summary>Ambient adaptation for terrain buildings with no original skeletal clip.</summary>
    public sealed class RadicalCityBuildingMotion : MonoBehaviour
    {
        [Serializable] public struct Target
        {
            public Transform transform;
            public Vector3 restLocalPosition;
            public Vector3 localDirection;
            public float amplitudeScale;
        }
        [Tooltip("Metres of ambient travel; this is an adaptation, not a recovered per-building animation.")]
        [Min(0)] public float amplitude=8;
        [Min(.1f)] public float duration=20;
        public float[] normalizedOriginalCurve=Array.Empty<float>();
        public Target[] targets=Array.Empty<Target>();
        public float CurrentOffset { get; private set; }
        void LateUpdate()
        {
            if(normalizedOriginalCurve.Length<2)return;
            float sample=Mathf.Repeat(Time.timeSinceLevelLoad,duration)/duration*(normalizedOriginalCurve.Length-1);
            int i=Mathf.Min((int)sample,normalizedOriginalCurve.Length-2);
            CurrentOffset=Mathf.LerpUnclamped(normalizedOriginalCurve[i],normalizedOriginalCurve[i+1],sample-i)*amplitude;
            foreach(var target in targets)
                if(target.transform)target.transform.localPosition=target.restLocalPosition+target.localDirection*CurrentOffset*(target.amplitudeScale>0?target.amplitudeScale:1);
        }
        void OnDisable()
        {
            foreach(var target in targets)if(target.transform)target.transform.localPosition=target.restLocalPosition;
            CurrentOffset=0;
        }
    }
}
