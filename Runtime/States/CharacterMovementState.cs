using System.Collections.Generic;
using HunterAllen.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    public abstract class CharacterMovementState : CharacterState
    {
        protected NavMeshAgent _agent;

        public CharacterMovementState(ICharacterStateMachine context) : base(context)
        {
            _agent = context.Agent;
            DefaultExitCondition = new Condition(DestinationCondition);
        }
        
        public override void OnEnterState()
        {
            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = false;
                _agent.SetDestination(ProvidePosition());
            }
        }

        public abstract Vector3 ProvidePosition();
        public abstract bool DestinationCondition();
    }
}