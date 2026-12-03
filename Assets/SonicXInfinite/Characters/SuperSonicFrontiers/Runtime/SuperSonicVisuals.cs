using System;
using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class SuperSonicVisuals : MonoBehaviour
    {
        public GameObject[] forms;public Animator[] animators;public ParticleSystem aura,boostTrail,impact;public TrailRenderer cyloopTrail;
        public SuperForm Form {get;private set;}public int AnimationChanges {get;private set;}
        string current;float animationUntil;string returnState="idle_fly_loop";
        Transform[] leftHands=new Transform[3],rightHands=new Transform[3];
        public Vector3 HandPoint(bool left=false){int i=(int)Form;var hands=left?leftHands:rightHands;if(!hands[i])foreach(var t in Animator.GetComponentsInChildren<Transform>())if(t.name==(left?"Hand_L":"Hand_R")){hands[i]=t;break;}return hands[i]?hands[i].position:transform.position+transform.forward*.8f;}
        public Animator Animator=>animators[(int)Form];
        public void SetForm(SuperForm form)
        {
            foreach(var ps in new[]{aura,boostTrail,impact})if(ps)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            Form=form;for(int i=0;i<forms.Length;i++)forms[i].SetActive(i==(int)form);current=null;
            var color=form==SuperForm.CyberSonic?Color.cyan:form==SuperForm.SuperSonic2?new Color(1,.35f,.12f):new Color(1,.8f,.12f);
            if(aura){var main=aura.main;main.startColor=color;var block=new MaterialPropertyBlock();block.SetColor("_UnlitColor",new Color(color.r,color.g,color.b,.35f));aura.GetComponent<ParticleSystemRenderer>().SetPropertyBlock(block);aura.Play();}Play("idle_fly_loop",true);Burst();
        }
        public bool Play(string state,bool loop=false,float hold=.6f)
        {
            if(!Animator||string.IsNullOrEmpty(state))return false;
            int hash=UnityEngine.Animator.StringToHash(state);if(!Animator.HasState(0,hash))return false;
            Animator.speed=1;if(current!=state||!loop){Animator.CrossFadeInFixedTime(hash,.06f,0,0);current=state;AnimationChanges++;}
            animationUntil=loop?float.PositiveInfinity:Time.time+hold;return true;
        }
        public void Locomotion(bool boosting,float speed,Vector2 move=default,float elevation=0)
        {
            if(Time.time<animationUntil&&float.IsFinite(animationUntil))return;
            string state=boosting?(move.x<-.2f?"boost_l_loop":move.x>.2f?"boost_r_loop":"boost_loop"):move.y<-.2f?"move_b_loop":move.x<-.3f?"move_l_shift_loop":move.x>.3f?"move_r_shift_loop":speed>3?"move_loop":returnState;
            if(current!=state)Play(state,true);
            if(boostTrail){if(boosting&&!boostTrail.isPlaying)boostTrail.Play();else if(!boosting&&boostTrail.isPlaying)boostTrail.Stop();}
        }
        public void Burst(){if(impact)impact.Play();}
        public void PauseAnimation(bool paused){foreach(var a in animators)if(a)a.speed=paused?0:1;}
    }
}
