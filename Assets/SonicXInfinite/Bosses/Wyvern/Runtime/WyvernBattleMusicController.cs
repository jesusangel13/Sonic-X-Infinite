using UnityEngine;
using UnityEngine.Audio;
namespace SonicXInfinite.Wyvern
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class WyvernBattleMusicController : MonoBehaviour
    {
        public AudioClip track;public AudioMixerGroup group;[Range(0,1)]public float volume=.52f;public float fadeSeconds=1.2f;
        public AudioSource Source {get;private set;}public int Starts {get;private set;}public bool Paused {get;private set;}
        float envelope,target,duck=1,duckUntil;
        void Awake(){Source=GetComponent<AudioSource>();Source.playOnAwake=false;Source.loop=true;Source.spatialBlend=0;Source.clip=track;Source.outputAudioMixerGroup=group;Source.volume=0;}
        public void Begin(bool restart=false){if(!Source)return;if(restart){Source.Stop();Source.time=0;}if(!Source.isPlaying&&!Paused){Source.Play();Starts++;}target=1;}
        public void Finish(){target=0;}
        public void Duck(float seconds=.5f){duckUntil=Time.unscaledTime+seconds;}
        public void Pause(){if(Paused)return;Paused=true;Source.Pause();}
        public void Resume(){if(!Paused)return;Paused=false;Source.UnPause();}
        public void ResetTrack(){Paused=false;Source.Stop();Source.time=0;envelope=target=0;Source.volume=0;}
        void Update(){envelope=Mathf.MoveTowards(envelope,target,Time.unscaledDeltaTime/Mathf.Max(.05f,fadeSeconds));duck=Mathf.MoveTowards(duck,Time.unscaledTime<duckUntil?.8f:1,Time.unscaledDeltaTime*3);Source.volume=volume*envelope*duck;if(target==0&&envelope==0&&Source.isPlaying)Source.Stop();}
        void OnDisable(){if(Source)Source.Stop();}
    }
}
