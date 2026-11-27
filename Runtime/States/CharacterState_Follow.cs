using System.Collections.Generic;
using HunterAllen.StateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Follow : CharacterMovementState
    {
        Character_TargetDetectionContext _targetDetectionContext;

        float _timeAwayFromTarget;
        public Vector3 InvestigationPoint;

        public CharacterState_Follow(ICharacterStateMachine context, Character_TargetDetectionContext targetDetectionContext) : base(context)
        {
            _targetDetectionContext = targetDetectionContext;
        }
    
        public override void OnUpdateState()
        {
            if (Time.frameCount % 5 == 0)
            {
                // _targetDetectionContext.AssignClosestAvailableTarget();
            }
    
            if (!_targetDetectionContext.KnowsWhereTargetIs())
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
        
        public override Vector3 ProvidePosition() => _context.Target.position;
        public override bool DestinationCondition() => _timeAwayFromTarget > 0.5f;
    }
}