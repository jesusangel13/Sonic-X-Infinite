using FMODUnity;
using SurgeEngine.Source.Code.Core.Character.States;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.System;
using UnityEngine;

namespace SonicXInfinite.Integracion
{
    // Native w06 UpReel placements and travel; Sonic uses Surge's existing hanging state.
    public sealed class RadicalUpReel : MonoBehaviour, IPointMarkerLoader
    {
        public Transform carriage;
        public HomingTarget target;
        public LineRenderer cable;
        public float length=32,firstSpeed=16,maxSpeed=20;
        public Vector3 exitDirection=Vector3.forward;
        CharacterBase rider;
        CharacterBase lastRider;
        float travel,speed,resetAt;
        bool used;
        FMOD.Studio.EventInstance reelSound;
        public int Attachments {get;private set;}
        public int Completed {get;private set;}
        public Vector3 GrabPosition=>carriage.position-Vector3.up*.15f;
        void Awake(){target.OnTargetReached.AddListener(Attach);speed=firstSpeed;Render();}
        public void Attach(CharacterBase player)
        {
            if(used||!player||player.Life.IsDead)return;
            used=true;rider=player;lastRider=player;Attachments++;target.gameObject.SetActive(false);
            if(player.StateMachine.GetState(out FBoost boost))boost.Active=false;
            player.StateMachine.SetState<FStateUpreel>();
            reelSound=RuntimeManager.CreateInstance("event:/CommonObjects/UpReel");reelSound.set3DAttributes(carriage.To3DAttributes());reelSound.start();
        }
        void FixedUpdate()
        {
            if(rider)
            {
                if(rider.Life.IsDead||rider.StateMachine.CurrentState is not FStateUpreel){StopAudio();rider=null;resetAt=Time.time+2;return;}
                speed=Mathf.MoveTowards(speed,maxSpeed,20*Time.fixedDeltaTime);
                travel=Mathf.Min(length,travel+speed*Time.fixedDeltaTime);Render();
                if(reelSound.isValid())reelSound.set3DAttributes(carriage.To3DAttributes());
                rider.Rigidbody.MovePosition(GrabPosition);
                rider.Rigidbody.MoveRotation(Quaternion.LookRotation(exitDirection,Vector3.up));
                if(travel>=length)
                {
                    StopAudio();var p=rider;rider=null;Completed++;resetAt=Time.time+2;
                    p.Kinematics.SetDetachTime(.2f);p.StateMachine.SetState<FStateAir>(true);p.Rigidbody.position+=Vector3.up;
                    p.Rigidbody.linearVelocity=Vector3.up*15+exitDirection*(15f/4);
                }
            }
            else if(used&&Time.time>resetAt)
            {
                if(lastRider&&Vector3.Distance(lastRider.transform.position,carriage.position)<8)return;
                used=false;travel=0;speed=firstSpeed;Render();target.gameObject.SetActive(true);
            }
        }
        void Render()
        {
            carriage.position=transform.position+Vector3.down*(length-travel);
            if(cable){cable.SetPosition(0,transform.position);cable.SetPosition(1,carriage.position);}
        }
        void StopAudio(){if(reelSound.isValid()){reelSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);reelSound.release();reelSound.clearHandle();}}
        public void Load(){StopAudio();if(rider&&rider.StateMachine.CurrentState is FStateUpreel)rider.StateMachine.SetState<FStateAir>();rider=null;lastRider=null;travel=0;speed=firstSpeed;used=false;Render();if(target)target.gameObject.SetActive(true);}
        void OnDisable(){StopAudio();if(rider&&rider.StateMachine.CurrentState is FStateUpreel)rider.StateMachine.SetState<FStateAir>();rider=null;}
        void OnDestroy(){if(target)target.OnTargetReached.RemoveListener(Attach);}
    }
}



