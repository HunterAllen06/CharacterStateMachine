using System.Collections.Generic;
using HunterAllen.StateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Follow : CharacterMovementState
    {
        CharacterBrain _brain;

        float _timeAwayFromTarget;
        public Vector3 InvestigationPoint;

        public CharacterState_Follow(ICharacterStateMachine context, CharacterBrain brain) : base(context)
        {
            _brain = brain;
        }
    
        public override void OnUpdateState()
        {
            if (Time.frameCount % 5 == 0)
            {
                // _targetDetectionContext.AssignClosestAvailableTarget();
            }
    
            if (!_brain.HasCurrentPoint.EvaluateCondition())
            {
                _timeAwayFromTarget += Time.deltaTime;
                return;
            }
            else if (_timeAwayFromTarget > 0f)
            {
                _timeAwayFromTarget = 0f;
            }
    
            _agent.SetDestination(ProvidePosition());
        }
        
        public override Vector3 ProvidePosition() => _brain.CurrentPoint;
        public override bool DestinationCondition() => _timeAwayFromTarget > 0.5f;
    }
}