using System.Collections;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    [DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
    public sealed class RadicalAct1Music : MonoBehaviour
    {
        public AudioSource Source { get; private set; }
        public int Starts { get; private set; }
        bool ending;
        void Awake()
        {
            Source=GetComponent<AudioSource>();
            Source.playOnAwake=false;
            Source.loop=true;
            Source.spatialBlend=0;
        }
        IEnumerator Start()
        {
            // The scene context instantiates Stage before its first gameplay frame.
            yield return null;
            if(Stage.Instance && Stage.Instance.BackgroundMusicEmitter)
                Stage.Instance.BackgroundMusicEmitter.Stop();
            if(Source.clip && !Source.isPlaying){Source.Play();Starts++;}
        }
        void Update()
        {
            if(ending || !Stage.Instance || Stage.Instance.Data.State!=StageState.Goal)return;
            ending=true;
            Source.Stop();
        }
        void OnDisable(){StopAllCoroutines();if(Source)Source.Stop();}
    }
}
