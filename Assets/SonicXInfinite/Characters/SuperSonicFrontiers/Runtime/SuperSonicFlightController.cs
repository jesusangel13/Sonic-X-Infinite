using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SuperSonicFlightController : MonoBehaviour
    {
        public WyvernBattleManager battle;public WyvernArenaInput input;public SuperSonicVisuals visuals;public Transform view;
        public Rigidbody Body {get;private set;}public Vector3 Velocity {get;private set;}public bool Boosting {get;private set;}
        public bool LockOn=true;public bool MotionOwned;public float DodgeUntil {get;private set;}
        public float BoostEnergy=100;public float boostDrain=18,boostRecovery=12;bool boostExhausted;float lastDodge;public Vector3 Position=>Body?Body.position:transform.position;
        void Awake(){Body=GetComponent<Rigidbody>();Body.useGravity=false;Body.isKinematic=true;Body.interpolation=RigidbodyInterpolation.Interpolate;}
        void Update()
        {
            if(!battle||!battle.CanControl)return;if(input.Lock)LockOn=!LockOn;
            if(input.Dodge&&Time.time-lastDodge>.7f){lastDodge=Time.time;DodgeUntil=Time.time+.28f;visuals.Play(input.Move.x<0?"avoid_l":"avoid_r",false,.35f);battle.audio.Play("dodge",Position);}
            if(input.FormPressed>=0)battle.TransformTo((SuperForm)input.FormPressed);
            if(input.CycleForm)battle.TransformTo((SuperForm)(((int)visuals.Form+1)%3));
            if(!input.Boost||battle.config.InfiniteBoost)boostExhausted=false;bool boost=input.Boost&&!MotionOwned&&!boostExhausted&&(battle.config.InfiniteBoost||BoostEnergy>0);if(boost&&!Boosting)battle.audio.Play("boost",Position);Boosting=boost;BoostEnergy=battle.config.InfiniteBoost?100:Mathf.Clamp(BoostEnergy+(boost?-boostDrain:boostRecovery)*Time.deltaTime,0,100);if(BoostEnergy<=0&&!battle.config.InfiniteBoost)boostExhausted=true;
            if(!MotionOwned)visuals.Locomotion(Boosting,Velocity.magnitude,input.Move,input.Elevation);
        }
        void FixedUpdate()
        {
            if(!battle||!battle.CanControl||MotionOwned){Velocity=Vector3.zero;return;}
            var config=battle.config;Vector3 forward=Vector3.ProjectOnPlane(view.forward,Vector3.up).normalized;if(forward.sqrMagnitude<.01f)forward=Vector3.forward;var right=Vector3.Cross(Vector3.up,forward);
            Vector3 direction=forward*input.Move.y+right*input.Move.x+Vector3.up*input.Elevation;
            if(Boosting&&direction.sqrMagnitude<.01f)direction=LockOn?(battle.boss.TargetPoint-Position).normalized:view.forward;
            direction=Vector3.ClampMagnitude(direction,1);float speed=Boosting?config.boostSpeed:config.flightSpeed;
            Velocity=Vector3.MoveTowards(Velocity,direction*speed,(direction.sqrMagnitude>.01f?config.acceleration:config.deceleration)*Time.fixedDeltaTime);
            if(Time.time<DodgeUntil)Velocity=right*(input.Move.x<0?-1:1)*55;
            Velocity=SoftenBoundary(Velocity);var next=ClampPosition(Position+Velocity*Time.fixedDeltaTime);var away=next-battle.boss.TargetPoint;float surface=battle.boss.HurtRadius+2.5f;if(away.magnitude<surface)next=ClampPosition(battle.boss.TargetPoint+(away.sqrMagnitude>.01f?away.normalized:-transform.forward)*surface);Body.MovePosition(next);
            var facing=LockOn?battle.boss.TargetPoint-Position:Velocity;
            if(facing.sqrMagnitude>.1f)Body.MoveRotation(Quaternion.Slerp(Body.rotation,Quaternion.LookRotation(facing.normalized,Vector3.up),1-Mathf.Exp(-10*Time.fixedDeltaTime)));
        }
        Vector3 ClampPosition(Vector3 pos){var c=battle.config;pos.x=Mathf.Clamp(pos.x,-c.arenaHalfSize,c.arenaHalfSize);pos.z=Mathf.Clamp(pos.z,-c.arenaHalfSize,c.arenaHalfSize);pos.y=Mathf.Clamp(pos.y,c.minAltitude,c.maxAltitude);return pos;}
        Vector3 SoftenBoundary(Vector3 velocity){var c=battle.config;var p=Position;float zone=Mathf.Max(1,c.boundarySoftness);for(int i=0;i<3;i++){float low=i==1?c.minAltitude:-c.arenaHalfSize,high=i==1?c.maxAltitude:c.arenaHalfSize;if(velocity[i]>0)velocity[i]*=Mathf.Clamp01((high-p[i])/zone);else if(velocity[i]<0)velocity[i]*=Mathf.Clamp01((p[i]-low)/zone);}return velocity;}
        public void SetPosition(Vector3 pos){Body.position=ClampPosition(pos);}
        public void ResetFlight(Vector3 pos){MotionOwned=false;Boosting=false;BoostEnergy=100;boostExhausted=false;Velocity=Vector3.zero;SetPosition(pos);Body.rotation=Quaternion.identity;LockOn=true;}
    }
}

