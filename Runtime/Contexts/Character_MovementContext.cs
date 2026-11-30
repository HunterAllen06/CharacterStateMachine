using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public struct Character_MovementContext
    {
        public void SetAgentMovement(NavMeshAgent agent, Character_MovementProfile profile)
        {
            agent.speed = profile.Speed;
            agent.angularSpeed = profile.TurnSpeed;
            agent.acceleration = profile.Acceleration;
        }
    }
}