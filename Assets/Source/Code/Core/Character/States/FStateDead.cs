using SurgeEngine.Source.Code.Core.Character.States.BaseStates;
using SurgeEngine.Source.Code.Core.Character.System;
using SurgeEngine.Source.Code.Core.Character.States.Characters.Sonic.SubStates;
using UnityEngine;

namespace SurgeEngine.Source.Code.Core.Character.States
{
    public class FStateDead : FCharacterState
    {
        public FStateDead(CharacterBase owner) : base(owner)
        {
            
        }

        public override void OnEnter()
        {
            base.OnEnter();
            if (StateMachine.GetState(out FBoost boost)) boost.Active = false;
            Character.Flags.Clear();
            Kinematics.IsKinematic = false;
            Rigidbody.isKinematic = false;
            Rigidbody.angularVelocity = Vector3.zero;
            Rigidbody.linearVelocity = Vector3.down * 8;
            // Reuse the character's authored fall animation and existing death sound.
            Animation.StateAnimator.TransitionToState("FallDamage", 0.1f);
        }

        public override void OnFixedTick(float dt)
        {
            Kinematics.ApplyGravity(Kinematics.Gravity);
        }
    }
}
