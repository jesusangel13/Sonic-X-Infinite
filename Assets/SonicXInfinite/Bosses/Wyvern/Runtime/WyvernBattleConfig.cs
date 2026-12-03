using System;
using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public enum SuperSkill { HomingAttack, Combo, SonicBoom, HomingShot, CycloneKick, CrossSlash, LoopKick, SpinSlash, WildRush, Stomp, GrandSlam, PhantomRush, QuickCyloop, RecoverySmash }
    public enum SuperForm { SuperSonic, SuperSonic2, CyberSonic }
    public enum WyvernState { Idle, Patrol, Chase, MissileAttack, ChargeAttack, BodyAttack, Stun, Recovery, Defeated }
    public enum ArenaState { Introduction, Combat, QTE, Finale, Victory, Defeat }
    [Serializable] public class SkillDefinition
    {
        public SuperSkill skill;public string title,animation,audioCue;
        public float damage=60,range=9,windup=.2f,window=.2f,recovery=.35f,cooldown=.8f;
        public int hits=1;public bool projectile,rush;public Color color=new Color(1,.7f,.1f);
    }
    [CreateAssetMenu(menuName="Sonic X Infinite/Wyvern Battle Config")]
    public sealed class WyvernBattleConfig : ScriptableObject
    {
        public float arenaHalfSize=2000,minAltitude=8,maxAltitude=1500,boundarySoftness=140;
        public bool InfiniteBoost=true,SuperSonicInvulnerable=true,InfiniteRings=false,endBattleAtZeroRings=false;
        public float bossCruiseAltitude=320,bossMinAltitude=70,bossMaxAltitude=1300,bossCruiseRadius=600,bossTurnSpeed=.65f;
        public float flightSpeed=90,boostSpeed=240,acceleration=180,deceleration=120;
        public int initialRings=300;public float ringDrainPerSecond=.05f;
        public float bossHealth=6500,phase2Threshold=.5f,finalThreshold=.1f;
        public float bossSpeed=80,missileSpeed=155,returnedMissileSpeed=320,energyShotSpeed=320,missileTurnDegrees=105,missileInterval=5,parrySeconds=.42f,perfectSeconds=.1f;
        public int missileRingPenalty=0,bodyRingPenalty=0;public float returnedMissileDamage=220;
        public float superSonic2DamageMultiplier=1.35f,cyberSonicDamageMultiplier=1.7f;
        public SkillDefinition[] skills=Array.Empty<SkillDefinition>();
        public SkillDefinition Get(SuperSkill skill)=>Array.Find(skills,s=>s.skill==skill);
    }
}
