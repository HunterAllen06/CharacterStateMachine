using HunterAllen.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public class Character_WanderContext
    {
        public NavMeshAgent Agent { get; set; }

        [Tooltip("How far a new wander point can be set.")]
        public float WanderRadius = 24f;
        
        [Tooltip("How close to the current wander point the agent needs to get until considered complete.")]
        public float WanderTolerance = 1.5f;
        
        [Tooltip("How long to wait after reaching a wander point.")] 
        public float WanderInterval = 3f;
    
        public Character_WanderContext()
        {
            WanderRadius = 24f;
            WanderTolerance = 1.5f;
            WanderInterval = 3f;
        }

        public Vector3 ProvidePosition() => GetRandomPointInRadius(Agent.transform.position, WanderRadius);
        public bool DestinationCondition() => Vector3.Distance(Agent.transform.position, Agent.destination) < WanderTolerance;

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