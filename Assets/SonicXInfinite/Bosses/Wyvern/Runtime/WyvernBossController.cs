using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernBossController : MonoBehaviour
    {
        public WyvernBattleManager battle;public Animator animator;public Transform head;
        public WyvernState State {get;private set;}public float Health {get;private set;}public bool Phase2 {get;private set;}
        public Vector3 TargetPoint=>head?head.position:transform.position;public float HurtRadius=20,cameraClearanceRadius=34;
        float clock,nextAttack,stateUntil,stunReadyAfter;Vector3 chargeDirection,flightVelocity;bool contact;string clip;
        public int Hits {get;private set;}public int MissileBursts {get;private set;}
        public void ResetBoss(){Health=battle.config.bossHealth;Phase2=false;flightVelocity=Vector3.zero;clock=0;nextAttack=3;stateUntil=0;stunReadyAfter=0;Hits=0;MissileBursts=0;transform.position=new Vector3(0,85,75);transform.rotation=Quaternion.Euler(0,180,0);Enter(WyvernState.Idle,"idle_loop");}
        public void Play(string name){if(!animator)return;int h=Animator.StringToHash(name);if(clip!=name&&animator.HasState(0,h)){clip=name;animator.CrossFadeInFixedTime(h,.2f);}}
        void Enter(WyvernState state,string animation){State=state;Play(animation);}
        void Update()
        {
            if(!battle||!battle.IsSimulating)return;float dt=Time.deltaTime;clock+=dt;
            if(State==WyvernState.Defeated)return;
            if(State==WyvernState.Stun){Glide(dt,.45f);if(clock>=stateUntil){Enter(WyvernState.Recovery,"damage_stun01_end");stateUntil=clock+.8f;}return;}
            if(State==WyvernState.Recovery){Glide(dt,.65f);if(clock>=stateUntil)Enter(WyvernState.Chase,"move01_loop");return;}
            if(State==WyvernState.ChargeAttack||State==WyvernState.BodyAttack)
            {
                if(clock<stateUntil-1.3f)return;
                var previous=TargetPoint;transform.position+=chargeDirection*battle.config.bossSpeed*(Phase2?2.7f:2.1f)*dt;
                if(!contact&&WyvernMissile.DistanceToSegment(battle.player.Position,previous,TargetPoint)<HurtRadius+3){contact=true;battle.HurtPlayer(battle.config.bodyRingPenalty);}
                if(clock>=stateUntil){Enter(WyvernState.Recovery,"move01_loop");stateUntil=clock+.8f;}Clamp();return;
            }
            if(State==WyvernState.MissileAttack){Glide(dt,.7f);if(clock>=stateUntil){FireMissiles(Phase2?6:3);Enter(WyvernState.Chase,"move01_loop");}return;}
            var config=battle.config;float radius=config.bossCruiseRadius;Vector3 desired=battle.player.Position+new Vector3(Mathf.Sin(clock*.055f)*radius,100+Mathf.Sin(clock*.09f)*130,Mathf.Cos(clock*.043f)*radius);
            desired.y=Mathf.Clamp(Mathf.Max(battle.player.Position.y+100,config.bossCruiseAltitude)+Mathf.Sin(clock*.09f)*130,config.bossMinAltitude+30,config.bossMaxAltitude-80);Vector3 dir=desired-transform.position;
            var wanted=dir.normalized*config.bossSpeed*(Phase2?1.2f:1);flightVelocity=Vector3.Lerp(flightVelocity,wanted,1-Mathf.Exp(-dt*1.2f));transform.position+=flightVelocity*dt;
            if(flightVelocity.sqrMagnitude>1)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(flightVelocity,Vector3.up),1-Mathf.Exp(-dt*config.bossTurnSpeed));
            Clamp();if(clock>=nextAttack){nextAttack=clock+battle.config.missileInterval*(Phase2?.6f:1)+2;if((int)clock%3==0)StartCharge();else{Enter(WyvernState.MissileAttack,"attack_armer01");stateUntil=clock+1.1f;battle.audio.Play("warning",TargetPoint);battle.music.Duck();}}
            else if(State==WyvernState.Idle)Enter(WyvernState.Patrol,"move01_loop");
        }
        void Glide(float dt,float factor){transform.position+=transform.forward*battle.config.bossSpeed*factor*dt;Clamp();}
        void Clamp(){var p=transform.position;float h=battle.config.arenaHalfSize-150;p.x=Mathf.Clamp(p.x,-h,h);p.z=Mathf.Clamp(p.z,-h,h);p.y=Mathf.Clamp(p.y,battle.config.bossMinAltitude,battle.config.bossMaxAltitude);transform.position=p;}
        public void StartCharge(){contact=false;chargeDirection=(battle.player.Position-TargetPoint).normalized;Enter(Phase2?WyvernState.BodyAttack:WyvernState.ChargeAttack,Phase2?"attack_scratch01_l":"attack_counter01");stateUntil=clock+2.4f;battle.audio.Play("roar",TargetPoint);}
        public void FireMissiles(int count){MissileBursts++;for(int i=0;i<count;i++){Vector3 side=transform.right*((i%2==0?-1:1)*(7+i));battle.missiles.Launch(TargetPoint+side+Vector3.up*3,transform.forward+side.normalized*.7f);}battle.audio.Play("launch",TargetPoint);}
        public void Damage(float damage,bool stun=false)
        {
            if(!battle.IsSimulating||State==WyvernState.Defeated||damage<=0)return;Hits++;Health=Mathf.Max(0,Health-damage);Phase2|=Health<=battle.config.bossHealth*battle.config.phase2Threshold;battle.Effect(TargetPoint,Color.red);battle.audio.Play("bossHit",TargetPoint);
            if(Health<=0){Enter(WyvernState.Defeated,"dead_finish_01");battle.Win();return;}
            if(stun&&State!=WyvernState.Stun&&clock>=stunReadyAfter){Enter(WyvernState.Stun,"damage_stun01_loop");stateUntil=clock+1.5f;stunReadyAfter=clock+6;nextAttack=stateUntil+2;}
            if(Health<=battle.config.bossHealth*battle.config.finalThreshold)battle.OfferFinal();
        }
        public void ForcePhase2(){Phase2=true;Health=Mathf.Min(Health,battle.config.bossHealth*.49f);}
        public void Restore(){Health=battle.config.bossHealth;Phase2=false;}
        public void RepositionNearPlayer(){transform.position=battle.player.Position+battle.player.transform.forward*160+Vector3.up*60;flightVelocity=Vector3.zero;Clamp();}
    }
}

