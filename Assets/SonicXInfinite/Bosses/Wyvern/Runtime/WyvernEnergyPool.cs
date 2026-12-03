using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernEnergyPool : MonoBehaviour
    {
        public WyvernBattleManager battle;public GameObject prefab;public int capacity=36;
        struct Shot{public Transform t;public WyvernEnergyStyle style;public float damage,life;public Vector3 direction;}
        Shot[] shots;
        void Awake(){shots=new Shot[capacity];for(int i=0;i<capacity;i++){shots[i].t=Instantiate(prefab,transform).transform;shots[i].style=shots[i].t.GetComponent<WyvernEnergyStyle>();shots[i].t.gameObject.SetActive(false);}}
        public void Fire(Vector3 pos,Vector3 target,float damage,Color color,SuperSkill skill=SuperSkill.HomingShot){for(int i=0;i<shots.Length;i++)if(!shots[i].t.gameObject.activeSelf){shots[i].t.position=pos;shots[i].direction=(target-pos).normalized;shots[i].t.rotation=Quaternion.LookRotation(shots[i].direction);shots[i].damage=damage;shots[i].life=0;if(shots[i].style)shots[i].style.Select(skill);shots[i].t.gameObject.SetActive(true);return;}}
        void Update(){if(!battle.IsSimulating)return;for(int i=0;i<shots.Length;i++){ref Shot s=ref shots[i];if(!s.t.gameObject.activeSelf)continue;var before=s.t.position;var toTarget=battle.boss.TargetPoint-before;float speed=battle.config.energyShotSpeed;float turn=Mathf.Clamp((speed*2)/Mathf.Max(5,toTarget.magnitude),5,40);s.direction=Vector3.RotateTowards(s.direction,toTarget.normalized,Time.deltaTime*turn,0);s.t.rotation=Quaternion.LookRotation(s.direction);s.t.position+=s.direction*speed*Time.deltaTime;s.life+=Time.deltaTime;if(WyvernMissile.DistanceToSegment(battle.boss.TargetPoint,before,s.t.position)<battle.boss.HurtRadius){battle.combat.Hit(s.damage);s.t.gameObject.SetActive(false);}else if(s.life>6)s.t.gameObject.SetActive(false);}}
        public void Clear(){if(shots!=null)foreach(var s in shots)s.t.gameObject.SetActive(false);}
    }
}
