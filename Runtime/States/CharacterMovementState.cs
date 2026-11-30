using System.Collections.Generic;
using HunterAllen.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    public abstract class CharacterMovementState : CharacterState
    {
        protected NavMeshAgent _agent;
        protected Character_MovementContext _movementContext;
        protected Character_MovementProfile _movementProfileOnEnter;
        protected Character_MovementProfile _movementProfileOnExit;

        bool _hasMovementContext;
        bool _hasMovementProfileOnEnter;
        bool _hasMovementProfileOnExit;

        public CharacterMovementState(ICharacterStateMachine context) : base(context)
        {
            _agent = context.Agent;
            DefaultExitCondition = new Condition(DestinationCondition);
        }
        public CharacterMovementState ProvideMovementContext(Character_MovementContext movementContext)
        {
            _movementContext = movementContext;
            _hasMovementContext = true;
            return this;
        }
        public CharacterMovementState BindMovementProfileToStateEnter(Character_MovementProfile movementProfile)
        {
            _movementProfileOnEnter = movementProfile;
            _hasMovementProfileOnEnter = true;
            return this;
        }
        public CharacterMovementState BindMovementProfileToStateExit(Character_MovementProfile movementProfile)
        {
            _movementProfileOnExit = movementProfile;
            _hasMovementProfileOnExit = true;
            return this;
        }

        public override void OnEnterState()
        {
            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = false;
                _agent.SetDestination(ProvidePosition());
            }
            if (_hasMovementContext && _hasMovementProfileOnEnter)
            {
                _movementContext.SetAgentMovement(_agent, _movementProfileOnEnter);
            }
        }
        public override void OnExitState()
        {
            if (_hasMovementContext && _hasMovementProfileOnExit)
            {
                _movementContext.SetAgentMovement(_agent, _movementProfileOnExit);
            }
        }

        public abstract Vector3 ProvidePosition();
        public abstract bool DestinationCondition();
    }
}