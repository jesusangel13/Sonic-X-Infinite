using UnityEngine;
using SurgeEngine.Source.Code.Core.Character.System;
[RequireComponent(typeof(AudioSource))]
public class PoliceHelicopterAI : MonoBehaviour
{
    public Transform player;
    public Transform mainRotor;
    public float rotorSpeed=3000f,speed=15f,rotationSpeed=3f,hoverHeight=20f,hoverAmplitude=0.6f,hoverSpeed=2f,followDistance=5f;
    public float forwardTilt=12f,bankAngle=20f,maxAudioDistance=150f;
    public AudioSource rotorAudio;
    public AudioSource policeRadio;
    public AudioClip[] policeVoices;
    public float minRadioDelay=8f,maxRadioDelay=20f;
    float hoverTimer,nextRadio;
    void Start(){
        if(player==null){var s=FindFirstObjectByType<CharacterBase>(); if(s!=null) player=s.transform;}
        if(rotorAudio==null) rotorAudio=GetComponent<AudioSource>();
        if(rotorAudio){rotorAudio.loop=true;rotorAudio.spatialBlend=1;rotorAudio.rolloffMode=AudioRolloffMode.Logarithmic;rotorAudio.minDistance=10;rotorAudio.maxDistance=maxAudioDistance;if(!rotorAudio.isPlaying) rotorAudio.Play();}
        nextRadio=Time.time+Random.Range(minRadioDelay,maxRadioDelay);
    }
    void Update(){if(player==null)return; if(mainRotor) mainRotor.Rotate(0,rotorSpeed*Time.deltaTime,0,Space.Self);
        hoverTimer+=Time.deltaTime*hoverSpeed;
        Vector3 target=player.position-player.forward*followDistance+Vector3.up*(hoverHeight+Mathf.Sin(hoverTimer)*hoverAmplitude);
        transform.position=Vector3.Lerp(transform.position,target,speed*Time.deltaTime);
        Vector3 dir=player.position-transform.position; dir.y=0;
        if(dir.sqrMagnitude>0.01f){
            Quaternion look=Quaternion.LookRotation(dir);
            float bank=Mathf.Clamp(-Mathf.DeltaAngle(transform.eulerAngles.y,look.eulerAngles.y),-bankAngle,bankAngle);
            Quaternion rot=Quaternion.Euler(forwardTilt,look.eulerAngles.y,bank);
            transform.rotation=Quaternion.Slerp(transform.rotation,rot,rotationSpeed*Time.deltaTime);
        }
        if(rotorAudio){
            float d=Vector3.Distance(transform.position,player.position);
            rotorAudio.volume=Mathf.Clamp01(1f-d/maxAudioDistance);
            rotorAudio.pitch=Mathf.Lerp(0.95f,1.1f,speed/25f);
        }
        if(policeRadio && policeVoices!=null && policeVoices.Length>0 && Time.time>=nextRadio && !policeRadio.isPlaying){
            policeRadio.clip=policeVoices[Random.Range(0,policeVoices.Length)];
            policeRadio.Play();
            nextRadio=Time.time+Random.Range(minRadioDelay,maxRadioDelay);
        }
    }
}