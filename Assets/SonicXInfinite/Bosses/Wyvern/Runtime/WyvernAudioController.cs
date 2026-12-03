using System;
using UnityEngine;
using UnityEngine.Audio;
namespace SonicXInfinite.Wyvern
{
    [Serializable]public class WyvernSound {public string id;public AudioClip clip;public bool voice;[Range(0,1)]public float gain=.6f;}
    public sealed class WyvernAudioController : MonoBehaviour
    {
        public WyvernSound[] sounds=Array.Empty<WyvernSound>();public AudioMixer mixer;public AudioMixerGroup sfxGroup,voiceGroup,uiGroup,ambienceGroup;
        AudioSource[] pool;int next;float voiceAfter;public int Played {get;private set;}
        void Awake(){pool=new AudioSource[14];for(int i=0;i<pool.Length;i++){var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;s.outputAudioMixerGroup=sfxGroup;pool[i]=s;}}
        public void Play(string id,Vector3 position){var cue=Array.Find(sounds,s=>s.id==id);if(cue?.clip==null)return;var a=pool[next++%pool.Length];a.Stop();a.outputAudioMixerGroup=cue.voice?voiceGroup:id=="ui"?uiGroup:sfxGroup;a.clip=cue.clip;a.volume=cue.gain;a.Play();Played++;}
        public void Voice(){if(Time.time<voiceAfter)return;voiceAfter=Time.time+3;Play("voice",transform.position);}
        public void Volume(string name,float linear){if(mixer)mixer.SetFloat(name+"Volume",linear<=.001f?-80:20*Mathf.Log10(linear));}
        public void StopAll(){if(pool!=null)foreach(var s in pool)s.Stop();}
        void OnDisable(){StopAll();}
    }
}
