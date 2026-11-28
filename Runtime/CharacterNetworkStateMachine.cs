#if MIRROR
using System;
using HunterAllen.StateMachine;
using Mirror;
using UnityEngine;
using UnityEngine.AI;

namespace HunterAllen.CharacterStateMachine
{
    [Serializable]
    public class CharacterNetworkStateMachine : NetworkStateMachineBehaviour, ICharacterStateMachine
    {
        [SerializeField]
        NavMeshAgent _agent;

        #if UNITY_EDITOR
        [SerializeField]
        bool _drawGizmos;
        #endif

        public CharacterBrain Brain { get; set; }
        public NavMeshAgent Agent { get => _agent; }
        [Obsolete]
        public Transform Target { get; set; }

        public Action<GameObject> OnTargetChange { get; set; }

        public float TimeUntilNextState { get; set; } = 3f;
        public float CurrentStateElapsedTime { get; set; }

        protected override void Update()
        {
            if (isServer)
            {
                ServerUpdate();
            }
        }
        [Server]
        protected virtual void ServerUpdate()
        {
            if (Brain != null) Brain.Update();
            base.Update();
        }
        
        #if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if (!_drawGizmos || Brain == null || Brain.Points == null) return;

            foreach (var id in Brain.Points.Keys)
            {
                Gizmos.color = Color.Lerp(Color.red, Color.yellow, Brain.Points[id].Item2);
                Gizmos.DrawWireSphere(Brain.Points[id].Item1, 0.75f);
            }
        }
        #endif
    }
}
#endif