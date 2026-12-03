using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernMissile : MonoBehaviour
    {
        public WyvernMissilePool pool;public TrailRenderer trail;public AudioSource propulsion;public bool Returned {get;private set;}
        float life;Vector3 direction;public Vector3 Direction=>direction;
        public bool Held {get;private set;}
        public void Catch(){Held=true;if(propulsion)propulsion.Stop();if(trail){trail.Clear();trail.emitting=false;}pool.battle.combat.CatchMissile(this);}
        public void Activate(Vector3 position,Vector3 forward){transform.position=position;direction=forward.normalized;transform.rotation=Quaternion.LookRotation(direction);life=0;Returned=false;Held=false;gameObject.SetActive(true);if(trail){trail.Clear();trail.emitting=true;trail.startColor=new Color(1,.2f,.05f);}if(propulsion){propulsion.pitch=1;propulsion.Play();}}
        public void Reflect(){if(Returned)return;Held=false;Returned=true;direction=(pool.battle.boss.TargetPoint-transform.position).normalized;pool.ReflectedOne();if(trail){trail.emitting=true;trail.startColor=Color.cyan;}if(propulsion){propulsion.pitch=1.2f;propulsion.Play();}}
        void Update()
        {
            if(!pool)pool=GetComponentInParent<WyvernMissilePool>();if(!pool||!pool.battle){gameObject.SetActive(false);return;}
            var b=pool.battle;if(Held){transform.position=b.visuals.HandPoint()+b.player.transform.forward*.45f;transform.rotation=Quaternion.LookRotation(b.player.transform.forward,Vector3.up);return;}if(!b.IsSimulating)return;float dt=Time.deltaTime;life+=dt;if(life>16){gameObject.SetActive(false);return;}
            Vector3 target=Returned?b.boss.TargetPoint:b.player.Position;var wanted=(target-transform.position).normalized;
            direction=Vector3.RotateTowards(direction,wanted,Mathf.Deg2Rad*(Returned?260:b.config.missileTurnDegrees)*dt,0);
            Vector3 previous=transform.position;float speed=Returned?b.config.returnedMissileSpeed:b.config.missileSpeed;transform.position+=direction*speed*dt;transform.rotation=Quaternion.LookRotation(direction);
            float distance=DistanceToSegment(target,previous,transform.position);
            if(Returned&&distance<b.boss.HurtRadius){pool.ReturnedOne();b.boss.Damage(b.config.returnedMissileDamage,true);Explode(Color.cyan);}
            else if(!Returned&&distance<4.8f&&b.combat.TryParry()){Catch();}
            else if(!Returned&&distance<1.5f){b.HurtPlayer(b.config.missileRingPenalty);Explode(Color.red);}
            else if(transform.position.y<1){Explode(Color.red);}
        }
        public static float DistanceToSegment(Vector3 p,Vector3 a,Vector3 c){var d=c-a;return Vector3.Distance(p,a+d*Mathf.Clamp01(Vector3.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
        void Explode(Color color){pool.battle.Effect(transform.position,color);pool.battle.audio.Play("explosion",transform.position);gameObject.SetActive(false);}
        void OnDisable(){if(propulsion)propulsion.Stop();}
    }
}
