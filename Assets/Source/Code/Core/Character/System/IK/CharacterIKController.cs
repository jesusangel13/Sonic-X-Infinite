using System;
using SurgeEngine.Source.Code.Core.StateMachine.Components;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace SurgeEngine.Source.Code.Core.Character.System.IK
{
    public class CharacterIKController : MonoBehaviour
    {
        [Header("Data")] 
        [SerializeField] private IKData leftFoot;
        [SerializeField] private IKData rightFoot;
        
        [Header("IK")]
        [SerializeField] private float weightSpeed = 14;
        [SerializeField] private string[] allowedStates;
        
        [Header("Ray Settings")]
        [SerializeField] private float rayLength = 0.7f;
        [SerializeField] private float rayVerticalOffset = 0.1f;
        [SerializeField] private float plantedOffset = 0.1f;
        [SerializeField] private LayerMask cullingMask;
        
        private StateAnimator _stateAnimator;
        private float _ikWeight;
        private CharacterBase _character;

        private void Awake()
        {
            _stateAnimator = GetComponent<StateAnimator>();
            _character = GetComponentInParent<CharacterBase>();
            _ikWeight = 0;

            leftFoot.Start = leftFoot.target.localPosition;
            rightFoot.Start = rightFoot.target.localPosition;
            leftFoot.ik.weight = 0;
            rightFoot.ik.weight = 0;
            leftFoot.constraint.weight = 1;
            rightFoot.constraint.weight = 1;
            
            leftFoot.Origin = leftFoot.constraint.transform.position + Vector3.up * rayVerticalOffset;
            rightFoot.Origin = rightFoot.constraint.transform.position + Vector3.up * rayVerticalOffset;
        }

        private void LateUpdate()
        {
            bool grounded = _character && !_character.Life.IsDead
                && _character.StateMachine.CurrentState is SurgeEngine.Source.Code.Core.Character.States.FStateIdle
                && _character.Kinematics.Speed < .2f;
            float value = grounded && IsAllowed() ? 1 : 0;
            // Never carry a planted foot into a jump, boost or an inverted surface.
            if (!grounded) _ikWeight = 0;
            _ikWeight = Mathf.Lerp(_ikWeight, value, Time.deltaTime * weightSpeed);
            
            SolveIK(leftFoot);
            SolveIK(rightFoot);
        }

        private void SolveIK(IKData data)
        {
            data.ik.weight = 0;
            data.constraint.weight = 1;
            Vector3 up = _character ? _character.transform.up : transform.up;
            data.Origin = data.constraint.transform.position + up * rayVerticalOffset;
            Color color = Color.red;
            
            if (_ikWeight > .001f && Physics.Raycast(data.Origin, -up, out var hit, rayLength, cullingMask, QueryTriggerInteraction.Ignore)
                && Vector3.Dot(up, hit.normal) > .65f)
            {
                data.ik.weight = _ikWeight;
                data.target.rotation = Quaternion.Slerp(data.target.rotation,
                    Quaternion.FromToRotation(up, hit.normal) * data.constraint.transform.rotation,
                    1f - Mathf.Exp(-weightSpeed * Time.deltaTime));
                var pos = hit.point + hit.normal * plantedOffset;
                data.target.position = Vector3.Lerp(data.target.position, pos, 1f - Mathf.Exp(-weightSpeed * Time.deltaTime));
                
                color = Color.green;
            }
            else
            {
                data.ik.weight = 0;
                data.target.localPosition = data.Start;
                data.target.localRotation = Quaternion.identity;
            }
            
            Debug.DrawRay(data.Origin, Vector3.down * rayLength, color);
        }

        private bool IsAllowed()
        {
            foreach (var allowedState in allowedStates)
            {
                if (_stateAnimator.GetCurrentAnimationState() == allowedState)
                {
                    return true;
                }
            }

            return false;
        }
    }

    [Serializable]
    public struct IKData
    {
        public MultiParentConstraint constraint;
        public TwoBoneIKConstraint ik;
        public Transform target;
        
        public Vector3 Origin { get; set; }
        public Vector3 Start { get; set; }
    }
}
