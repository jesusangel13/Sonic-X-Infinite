using System.Collections;
using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class SuperSonicCombatController : MonoBehaviour
    {
        public WyvernBattleManager battle;public SuperSkill selected=SuperSkill.HomingAttack;
        public float CyloopEnergy {get;private set;}public float PhantomEnergy {get;private set;}public int Combo {get;private set;}public bool Busy {get;private set;}
        public int ValidHits {get;private set;}public int Parries {get;private set;}public int PerfectParries {get;private set;}
        public float ParryRemaining=>Mathf.Max(0,parryUntil-Time.time);public bool PerfectWindow=>ParryRemaining>0&&Time.time-parryStarted<battle.config.perfectSeconds;
        float parryStarted=-100,parryUntil,phantomUntil,comboUntil;float[] ready=new float[14];
        public bool CounterActive {get;private set;}public int MissileCatches {get;private set;}public SuperSkill ActiveSkill {get;private set;}int punchIndex;WyvernMissile heldMissile;float comboBufferUntil;int chain;
        public void CatchMissile(WyvernMissile missile){heldMissile=missile;battle.audio.Play("catch",transform.position);MissileCatches++;StartCoroutine(ThrowCounter(missile));}
        IEnumerator ThrowCounter(WyvernMissile missile){Busy=true;CounterActive=true;battle.player.MotionOwned=true;battle.visuals.Play("parry_fly",false,.55f);float t=0;while(t<.48f&&battle.IsActive){if(battle.IsSimulating){t+=Time.deltaTime;FaceBoss();}yield return null;}if(!battle.IsActive){ResetCombat();yield break;}battle.visuals.Play("combo_punch02",false,.6f);t=0;while(t<.24f&&battle.IsActive){if(battle.IsSimulating){t+=Time.deltaTime;FaceBoss();}yield return null;}if(missile&&missile.gameObject.activeSelf&&battle.IsSimulating){missile.Reflect();battle.audio.Play("attack",transform.position);battle.visuals.Burst();}heldMissile=null;t=0;while(t<.3f&&battle.IsActive){if(battle.IsSimulating)t+=Time.deltaTime;yield return null;}CounterActive=false;Busy=false;battle.player.MotionOwned=false;}
        void FaceBoss(){var direction=battle.boss.TargetPoint-battle.player.Position;if(direction.sqrMagnitude>.01f)battle.player.Body.rotation=Quaternion.Slerp(battle.player.Body.rotation,Quaternion.LookRotation(direction,Vector3.up),1-Mathf.Exp(-18*Time.deltaTime));}
        void Update(){if(!battle.CanControl)return;var i=battle.input;if(i.SkillPressed>=0)selected=(SuperSkill)i.SkillPressed;if(i.CycleSkill!=0)selected=(SuperSkill)(((int)selected+i.CycleSkill+14)%14);if(i.Attack||i.AttackHeld)comboBufferUntil=Time.time+.22f;if(!Busy&&(i.AttackHeld||Time.time<comboBufferUntil))Activate(SuperSkill.Combo);if(i.Special)Activate(selected);if(i.Cyloop)Activate(SuperSkill.QuickCyloop);if(i.Parry)BeginParry();if(i.Final)battle.BeginFinalQTE();if(Time.time>comboUntil){Combo=0;chain=0;}}
        public void BeginParry(){if(Busy||!battle.CanControl)return;parryStarted=Time.time;parryUntil=Time.time+battle.config.parrySeconds;battle.visuals.Play("parry_fly_start",false,battle.config.parrySeconds);}
        public bool TryParry(){if(ParryRemaining<=0)return false;bool perfect=PerfectWindow;Parries++;if(perfect)PerfectParries++;parryUntil=0;battle.visuals.Play(perfect?"justparry":"parry_fly",false,.5f);battle.Effect(transform.position,perfect?Color.cyan:Color.yellow);battle.audio.Play(perfect?"perfectParry":"parry",transform.position);battle.cameraRig.Pulse(.6f);CyloopEnergy=Mathf.Min(100,CyloopEnergy+25);return true;}
        public bool Activate(SuperSkill skill)
        {
            if(!battle.CanControl||Busy||Time.time<ready[(int)skill])return false;var definition=battle.config.Get(skill);if(definition==null)return false;
            if(skill==SuperSkill.QuickCyloop&&CyloopEnergy<100)return false;if(skill==SuperSkill.PhantomRush&&PhantomEnergy<100)return false;
            ready[(int)skill]=Time.time+definition.cooldown;StartCoroutine(Execute(definition));return true;
        }
        IEnumerator Execute(SkillDefinition d)
        {
            Busy=true;ActiveSkill=d.skill;var p=battle.player;bool cyloop=d.skill==SuperSkill.QuickCyloop;bool punch=d.skill==SuperSkill.Combo;bool meleeApproach=punch&&Vector3.Distance(p.Position,battle.boss.TargetPoint)<65;int stage=chain%4;int hitCount=punch&&stage==2?2:d.hits;bool leftPunch=punch&&punchIndex++%2==1;p.MotionOwned=d.rush||cyloop||punch;
            if(cyloop){CyloopEnergy=0;if(battle.visuals.cyloopTrail){battle.visuals.cyloopTrail.Clear();battle.visuals.cyloopTrail.emitting=true;}}if(d.skill==SuperSkill.PhantomRush){PhantomEnergy=0;phantomUntil=Time.time+8;}
            string punchClip=stage==2?"combo_onetwo":stage==3?"combo_kick01":leftPunch?"combo_punch02":"combo_punch01";
            battle.visuals.Play(punch?punchClip:d.animation,false,d.windup+d.window+d.recovery);if(punch)battle.visuals.Animator.speed=1.55f;if(!d.projectile)battle.audio.Play(string.IsNullOrEmpty(d.audioCue)?(cyloop?"cyloop":"attack"):d.audioCue,p.Position);battle.audio.Voice();
            float elapsed=0;int hitIndex=0;Vector3 start=p.Position;Vector3 center=battle.boss.TargetPoint;
            while(elapsed<d.windup+d.window)
            {
                if(!battle.IsActive){ResetCombat();yield break;}if(!battle.IsSimulating){yield return null;continue;}
                elapsed+=Time.deltaTime;
                if(cyloop){float t=Mathf.Clamp01(elapsed/(d.windup+d.window));center=Vector3.Lerp(center,battle.boss.TargetPoint,Time.deltaTime*4);p.SetPosition(center+new Vector3(Mathf.Cos(t*Mathf.PI*2),Mathf.Sin(t*Mathf.PI*2)*.7f,Mathf.Sin(t*Mathf.PI*2))*(battle.boss.HurtRadius+7));battle.cameraRig.Cyloop=true;}
                else if(d.rush||punch)
                {
                    FaceBoss();var point=battle.boss.TargetPoint;Vector3 direction=(p.Position-point).normalized;float t=Mathf.Clamp01(elapsed/(d.windup+d.window));Vector3 end=point+direction*(battle.boss.HurtRadius+(punch?.45f:1.2f));
                    if(d.skill==SuperSkill.Stomp){var above=point+Vector3.up*(battle.boss.HurtRadius+12);end=elapsed<d.windup?above:Vector3.Lerp(above,point+Vector3.up*(battle.boss.HurtRadius+1),Mathf.Clamp01((elapsed-d.windup)/d.window));}
                    else if(d.skill==SuperSkill.CycloneKick||d.skill==SuperSkill.LoopKick){float angle=t*Mathf.PI*2;end=point+new Vector3(Mathf.Sin(angle)*6.2f,Mathf.Cos(angle)*6.2f,-1);}
                    else if(d.skill==SuperSkill.WildRush)end+=Vector3.Cross(direction,Vector3.up).normalized*(Mathf.Sin(t*Mathf.PI*6)*2);
                    if(!punch||meleeApproach)p.SetPosition(Vector3.MoveTowards(p.Position,end,Mathf.Max(160,battle.config.boostSpeed*1.4f)*Time.deltaTime));
                }
                if(elapsed>=d.windup&&hitIndex<hitCount&&elapsed>=d.windup+d.window*hitIndex/hitCount)
                {
                    if(d.projectile){hitIndex++;battle.audio.Play(string.IsNullOrEmpty(d.audioCue)?"attack":d.audioCue,p.Position);battle.projectiles.Fire(p.Position,battle.boss.TargetPoint,d.damage*Multiplier,d.color,d.skill);}
                    else if(cyloop){if(elapsed>=d.windup+d.window-.025f){hitIndex++;Hit(d.damage*Multiplier,true);}}
                    else if(punch?Vector3.Distance(battle.visuals.HandPoint(stage==2?hitIndex%2==1:leftPunch),battle.boss.TargetPoint)<=battle.boss.HurtRadius+1.2f:Vector3.Distance(p.Position,battle.boss.TargetPoint)<=d.range+battle.boss.HurtRadius){hitIndex++;Hit(d.damage*Multiplier);}
                }
                yield return null;
            }
            elapsed=0;while(elapsed<d.recovery&&battle.IsActive){if(battle.IsSimulating)elapsed+=Time.deltaTime;yield return null;}
            p.MotionOwned=false;Busy=false;if(punch)chain++;battle.cameraRig.Cyloop=false;if(battle.visuals.cyloopTrail)battle.visuals.cyloopTrail.emitting=false;
        }
        float Multiplier=>(battle.visuals.Form==SuperForm.SuperSonic?1:battle.visuals.Form==SuperForm.SuperSonic2?battle.config.superSonic2DamageMultiplier:battle.config.cyberSonicDamageMultiplier)*(Time.time<phantomUntil?1.5f:1);
        public void Hit(float damage,bool stun=false){ValidHits++;Combo++;comboUntil=Time.time+4;CyloopEnergy=Mathf.Min(100,CyloopEnergy+12);PhantomEnergy=Mathf.Min(100,PhantomEnergy+8);battle.boss.Damage(damage,stun);battle.visuals.Burst();}
        public void ChargeMeters(){CyloopEnergy=PhantomEnergy=100;}
        public void ResetCombat(){StopAllCoroutines();if(heldMissile&&heldMissile.gameObject.activeSelf)heldMissile.gameObject.SetActive(false);heldMissile=null;CounterActive=false;Busy=false;Combo=0;chain=0;comboBufferUntil=0;CyloopEnergy=PhantomEnergy=0;parryUntil=0;phantomUntil=0;System.Array.Clear(ready,0,ready.Length);if(battle.player)battle.player.MotionOwned=false;if(battle.cameraRig)battle.cameraRig.Cyloop=false;if(battle.visuals.cyloopTrail){battle.visuals.cyloopTrail.emitting=false;battle.visuals.cyloopTrail.Clear();}}
    }
}

