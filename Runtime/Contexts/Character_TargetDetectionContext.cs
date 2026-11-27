using HunterAllen.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public class Character_TargetDetectionContext
    {
        [Tooltip("How close a target has to be to be 'seen' by the agent. Also used for target sphere cast.\n" +
                 "The given path to any target will only ever be as short as the sphere cast's radius!")]
        public float TargetInterestRange = 20f;

        public LayerMask TargetLayer;

        public ICharacterStateMachine NpcContext { get; set; }
    
        public bool KnowsWhereTargetIs()
        {
            if (NpcContext.Target == null)
            {
                return false;
            }

            float distance = NpcContext.Agent.GetPathDistanceNonAlloc(NpcContext.Target.position);
            return distance <= TargetInterestRange;
        }
    }
}