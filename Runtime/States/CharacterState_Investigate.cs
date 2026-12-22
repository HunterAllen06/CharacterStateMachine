using HunterAllen.StateMachine;
using HunterAllen.Utility;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Investigate : CharacterMovementState
    {
        CharacterBrain _brain;

        public CharacterState_Investigate(ICharacterStateMachine context, CharacterBrain brain) : base(context)
        {
            _brain = brain;
        }

        public override void OnEnterState()
        {
            base.OnEnterState();

            _brain.OnInterest += OnInterest;
        }
        public override void OnUpdateState()
        {
            _agent.SetDestination(ProvidePosition());

            if (_agent.isPathStale && !_isPathStale) _isPathStale = true; 
        }
        public override void OnExitState()
        {
            _brain.OnInterest -= OnInterest;
            if (Vector3.Distance(_agent.transform.position, _agent.destination) <= 1f) _brain.MarkAsVisited(_brain.CurrentPointId);
            _isPathStale = false;
        }

        void OnInterest(Vector3 point)
        {
            
        }

        bool _isPathStale;
        public override Vector3 ProvidePosition() => _brain.CurrentPoint.ClosestPointOnNavMesh();
        public override bool DestinationCondition() => !_brain.HasCurrentPoint.EvaluateCondition() || Vector3.Distance(_agent.transform.position, _agent.destination) < 1f || _isPathStale;
    }
}