using System;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    public interface ICharacterStateMachine
    {
        public CharacterBrain Brain { get; set; }
        public NavMeshAgent Agent { get; }
        [Obsolete]
        public Transform Target { get; set; }

        public Action<GameObject> OnTargetChange { get; set; }

        public float TimeUntilNextState { get; set; }
        public float CurrentStateElapsedTime { get; set; }
    }
}