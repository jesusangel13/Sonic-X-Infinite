using SurgeEngine.Source.Code.Core.Character.States.BaseStates;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.StateMachine.Interfaces;
using SurgeEngine.Source.Code.Gameplay.CommonObjects;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.Interfaces;
using SurgeEngine.Source.Code.Gameplay.CommonObjects.PhysicsObjects;
using SurgeEngine.Source.Code.Infrastructure.Config;
using SurgeEngine.Source.Code.Infrastructure.Config.Sonic;
using SurgeEngine.Source.Code.Infrastructure.Custom;
using UnityEngine;

namespace SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic
{
    public class FStateHoming : FCharacterState, IStateTimeout
    {
        private HomingTarget _target;
        public HomingTarget CurrentTarget => _target;
        private float _timer;
        private bool _hadTarget;

        private readonly HomingConfig _config;

        public FStateHoming(CharacterBase owner) : base(owner)
        {
            owner.TryGetConfig(out _config);
        }

        public override void OnEnter()
        {
            base.OnEnter();

            if (StateMachine.GetState(out FBoost boost))
                boost.Active = false;

            _timer = 0f;
            _hadTarget = false;
            Timeout = _config.delay;

            PhysicsConfig config = Character.Config;
            Model.SetCollisionParam(config.jumpCollisionHeight, config.jumpCollisionCenter, config.jumpCollisionRadius);
        }

        public override void OnExit()
        {
            base.OnExit();

            Model.ResetCollisionToDefault();
            Model.Collision.isTrigger = false;
            _target = null;
        }

        public override void OnFixedTick(float dt)
        {
            base.OnFixedTick(dt);
            
            if (_target != null && _target.gameObject.activeInHierarchy)
            {
                Vector3 offset = _target.transform.position - Rigidbody.position;
                Vector3 direction = offset.normalized;
                // The actor collider becomes a trigger during homing. Sweep ahead so
                // this state still respects solid roads, walls, and target bodies.
                if (Physics.SphereCast(Rigidbody.position, Character.Model.Collision.radius,
                    direction, out var obstacle, Mathf.Min(offset.magnitude, _config.speed * dt + _target.DistanceThreshold), Character.Config.castLayer,
                    QueryTriggerInteraction.Ignore))
                {
                    if (_target.transform == obstacle.transform || _target.transform.IsChildOf(obstacle.transform))
                        ReachTarget();
                    else
                    {
                        Rigidbody.linearVelocity = Vector3.ProjectOnPlane(Rigidbody.linearVelocity, obstacle.normal);
                        StateMachine.SetState<FStateAir>();
                    }
                    return;
                }
                if (offset.magnitude <= _config.speed * dt + _target.DistanceThreshold)
                {
                    ReachTarget();
                    return;
                }
                Rigidbody.linearVelocity = direction * _config.speed;
                if (direction.sqrMagnitude > 0.001f)
                    Rigidbody.rotation = Quaternion.LookRotation(direction, Mathf.Abs(direction.y) > 0.99f ? Vector3.forward : Vector3.up);
                
                // If for some reason Sonic get stuck
                _timer += dt / _config.maxTime;
                if (_timer >= 1f)
                {
                    Debug.Log("Stuck");
                    Kinematics.ResetVelocity();
                    StateMachine.SetState<FStateAir>();
                }
            }
            else
            {
                if (_hadTarget)
                {
                    StateMachine.SetState<FStateAir>();
                    return;
                }
                if (Kinematics.CheckForGround(out var predictHit, CheckGroundType.Predict, 1f))
                {
                    if (!predictHit.transform.GetComponent<BreakableObject>())
                    {
                        StateMachine.SetState<FStateAir>();
                        Rigidbody.linearVelocity = Vector3.ClampMagnitude(Rigidbody.linearVelocity, 10f);
                        return;
                    }
                }
                
                Vector3 direction = Vector3.Cross(Character.transform.right, Vector3.up);
                Rigidbody.linearVelocity = direction * (_config.jumpDashDistance *
                                                        _config.JumpDashCurve.Evaluate(_timer));
                Rigidbody.rotation = Quaternion.LookRotation(direction, Vector3.up);
                
                _timer += dt / _config.jumpDashTime;
                if (_timer >= 1f)
                {
                    Debug.Log("Over time");
                    StateMachine.SetState<FStateAir>();
                }
            }
            
            bool foundDamageable = HurtBox.CreateBoxAttached(Character, Character.transform, Vector3.zero, Vector3.one * 0.5f, HurtBoxTarget.Enemy | HurtBoxTarget.Breakable);
            if (foundDamageable)
            {
                StateMachine.SetState<FStateAfterHoming>();
            }
        }

        public void SetTarget(HomingTarget target)
        {
            _timer = 0;
            _target = target;
            _hadTarget = target != null;

            if (_target != null)
            {
                Model.Collision.isTrigger = true;
            }
        }

        private void ReachTarget()
        {
            var target = _target;
            _target = null;
            target.OnTargetReached?.Invoke(Character);
            // Rail callbacks can change the state themselves.
            if (StateMachine.CurrentState != this) return;
            target.GetComponentInParent<IDamageable>()?.TakeDamage(Character);
            if (StateMachine.CurrentState == this) StateMachine.SetState<FStateAfterHoming>();
        }

        public float Timeout { get; set; }
    }
}
