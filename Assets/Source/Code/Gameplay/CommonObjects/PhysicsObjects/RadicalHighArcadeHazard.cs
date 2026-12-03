using SurgeEngine.Source.Code.Core.Character.System;
using UnityEngine;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    // A fixed, clearly warned arcade impact. No real weapon simulation or tracking after launch.
    public sealed class RadicalHighArcadeHazard : MonoBehaviour
    {
        [SerializeField] public Transform warning,projectile;
        [SerializeField] public AudioSource warningAudio;
        private Vector3 origin,target;
        private float timer,radius,warningTime;
        private CharacterBase player;
        private RadicalHighImpactPool pool;
        private bool environmental;
        public void Launch(Vector3 from,Vector3 destination,CharacterBase sonic,RadicalHighImpactPool impacts,bool bomb)
        {
            environmental=bomb;origin=from;target=destination;player=sonic;pool=impacts;timer=0;radius=bomb?3.5f:1.2f;warningTime=bomb?2.2f:1.25f;
            transform.position=target;warning.localPosition=Vector3.zero;projectile.position=origin;
            warning.localScale=new Vector3(radius*2,.04f,radius*2);projectile.gameObject.SetActive(false);
            gameObject.SetActive(true);if(warningAudio)warningAudio.Play();
        }
        private void Update()
        {
            timer+=Time.deltaTime;
            float pulse=1+Mathf.Sin(timer*12)*.07f;warning.localScale=new Vector3(radius*2*pulse,.04f,radius*2*pulse);
            if(timer<warningTime)return;
            projectile.gameObject.SetActive(true);
            float duration=environmental?.65f:Mathf.Clamp(Vector3.Distance(origin,target)/150f,.12f,.35f);
            float travel=Mathf.Clamp01((timer-warningTime)/duration);
            if(!environmental){projectile.localScale=new Vector3(.045f,.045f,1.4f);projectile.rotation=Quaternion.LookRotation((target-origin).normalized);}
            var next=Vector3.Lerp(origin,target,travel);
            // Buildings and bridge structures intercept the fictional projectile.
            if(Physics.Linecast(projectile.position,next,out var obstacle,1,QueryTriggerInteraction.Ignore)&&Vector3.Distance(obstacle.point,target)>1)
            {if(pool)pool.Play(obstacle.point);gameObject.SetActive(false);return;}
            projectile.position=next;
            if(travel<1)return;
            if(pool)pool.Play(target);
            if(!environmental&&player&&!player.Life.IsDead
                && Vector3.ProjectOnPlane(player.transform.position-target,Vector3.up).magnitude<radius+.25f
                && Mathf.Abs(player.transform.position.y-target.y)<2.2f)player.GetComponent<CharacterLife>()?.TakeDamage(this);
            gameObject.SetActive(false);
        }
    }
}
