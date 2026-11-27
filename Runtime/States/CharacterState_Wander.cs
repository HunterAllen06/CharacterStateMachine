using HunterAllen.StateMachine;
using HunterAllen.Utility;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Wander : CharacterMovementState
    {
        Character_WanderContext _wanderContext;

        public CharacterState_Wander(ICharacterStateMachine context, Character_WanderContext wanderContext) : base(context)
        {
            _wanderContext = wanderContext;
        }

        public override Vector3 ProvidePosition() => GetRandomPointInRadius(_agent.transform.position, _wanderContext.WanderRadius);
        public override bool DestinationCondition() => Vector3.Distance(_agent.transform.position, _agent.destination) < _wanderContext.WanderTolerance;

        /// <summary>
        /// Gets a random point on a nav mesh.
        /// </summary>
        /// <param name="center">The center of the circle.</param>
        /// <param name="radius">The radius of the circle.</param>
        /// <returns>The position of the random point.</returns>
        Vector3 GetRandomPointInRadius(Vector3 center, float radius)
        {
            Vector2 randomCircle = Random.insideUnitCircle * radius;
            Vector3 randomPoint = center + new Vector3(randomCircle.x, 0f, randomCircle.y);

            return randomPoint.ClosestPointOnNavMesh();
        }
    }
}