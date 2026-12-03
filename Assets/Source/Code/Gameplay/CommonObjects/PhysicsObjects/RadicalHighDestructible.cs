using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;
using UnityEngine;
using System.Linq;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;

namespace SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects
{
    [DisallowMultipleComponent]
    public sealed class RadicalHighDestructible : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int health = 1;
        [SerializeField] private RadicalHighImpactPool impactPool;
        [SerializeField, Min(0)] private float boostReward = 5;
        [SerializeField] private bool recycleOnDefeat;
        private bool destroyed;
        private int initialHealth;
        private Renderer[] visibleRenderers;
        private Collider[] activeColliders;
        private HomingTarget[] activeTargets;
        private float nextHit;
        private RadicalHighDestructionSequence sequence;
        public int Health => health;
        public int MaximumHealth => initialHealth;
        private void Awake()
        {
            initialHealth = health;
            sequence = GetComponent<RadicalHighDestructionSequence>();
            visibleRenderers = GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
            activeColliders = GetComponentsInChildren<Collider>().Where(c => c.enabled).ToArray();
            activeTargets = GetComponentsInChildren<HomingTarget>().Where(t => t.enabled).ToArray();
        }
        private void OnEnable()
        {
            destroyed = false; nextHit=0; health = initialHealth > 0 ? initialHealth : health;
            if(activeColliders!=null)foreach (var collider in activeColliders) collider.enabled = true;
            if(activeTargets!=null)foreach (var target in activeTargets) target.enabled = true;
            if(visibleRenderers!=null)foreach (var renderer in visibleRenderers) renderer.enabled = true;
        }
        public void SetRecycling(bool recycle) => recycleOnDefeat = recycle;
        public bool IsDestroyed => destroyed;
        public void SetImpactPool(RadicalHighImpactPool pool) => impactPool = pool;
        public void ConfigureHealth(int hits,float reward){health=initialHealth=Mathf.Max(1,hits);boostReward=reward;}
        public void BeginAccident()
        {
            if(destroyed)return;destroyed=true;
            foreach(var target in GetComponentsInChildren<HomingTarget>())target.enabled=false;
            if(sequence)sequence.Begin(null,impactPool);else Retire();
        }
        public void Retire(){if(recycleOnDefeat||sequence)gameObject.SetActive(false);else Destroy(gameObject);}

        public void TakeDamage(Component sender)
        {
            if (destroyed || !sender || Time.time<nextHit) return;
            nextHit=Time.time+.45f;
            if (--health > 0){if(sequence)sequence.Damaged(1f-(float)health/initialHealth);return;}
            destroyed = true;
            if(sequence)
            {
                foreach(var target in GetComponentsInChildren<HomingTarget>())target.enabled=false;
                sequence.Begin(sender,impactPool);
            }
            else
            {
            // Remove obstruction and targeting immediately, before the next physics step.
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            foreach (var target in GetComponentsInChildren<HomingTarget>()) target.enabled = false;
            foreach (var renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = false;
            if (impactPool) impactPool.Play(transform.position + Vector3.up);
            }
            var player = sender.GetComponentInParent<CharacterBase>();
            if (player && player.StateMachine.GetState(out FBoost boost)
                && (player.StateMachine.CurrentState is FStateHoming || boost.Active))
                boost.BoostEnergy += boostReward;
            if(!sequence)Retire();
        }
    }
}
