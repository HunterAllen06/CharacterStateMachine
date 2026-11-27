#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public struct Character_MovementContext
    {
        #if ODIN_INSPECTOR
        [Header("Walking"), InlineProperty, HideLabel]
        #endif
        public Character_MovementProfile WalkingProfile;

        #if ODIN_INSPECTOR
        [Header("Running"), InlineProperty, HideLabel]
        #endif
        public Character_MovementProfile RunningProfile;

        public void SetAgentMovement(NavMeshAgent agent, Character_MovementProfile profile)
        {
            agent.speed = profile.Speed;
            agent.angularSpeed = profile.TurnSpeed;
            agent.acceleration = profile.Acceleration;
        }
    }
}