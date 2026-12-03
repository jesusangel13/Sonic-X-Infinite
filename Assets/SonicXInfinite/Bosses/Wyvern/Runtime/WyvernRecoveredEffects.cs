using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    // Uses recovered game textures; emitter behaviour is reconstructed for Unity, not a CEMT runtime.
    public sealed class WyvernRecoveredEffects:MonoBehaviour
    {
        public WyvernBattleManager battle;public ParticleSystem leftFist,rightFist;public Material[] impactMaterials;public Material parryMaterial;
        public void Impact(ParticleSystem ps,Color color){if(impactMaterials==null||impactMaterials.Length==0)return;int index=(int)battle.combat.ActiveSkill%impactMaterials.Length;var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=battle.combat.CounterActive&&parryMaterial?parryMaterial:impactMaterials[index];var block=new MaterialPropertyBlock();block.SetColor("_UnlitColor",new Color(color.r*2,color.g*2,color.b*2,.85f));block.SetColor("_EmissiveColor",color*2);r.SetPropertyBlock(block);}
        void LateUpdate(){if(!battle||!battle.visuals)return;bool punching=battle.IsSimulating&&battle.combat.Busy&&!battle.combat.CounterActive;Follow(leftFist,true,punching);Follow(rightFist,false,punching);}
        void Follow(ParticleSystem ps,bool left,bool active){if(!ps)return;ps.transform.position=battle.visuals.HandPoint(left);if(active&&!ps.isPlaying)ps.Play();if(!active&&ps.isPlaying)ps.Stop();}
        void OnDisable(){if(leftFist)leftFist.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(rightFist)rightFist.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
    }
}
