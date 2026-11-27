using System.Collections.Generic;
using HunterAllen.StateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Wait : CharacterState
    {
        float _elapsedTime;
        public float WaitTime;
        
        public CharacterState_Wait(ICharacterStateMachine context, float waitTime = 3f) : base(context)
        {
            WaitTime = waitTime;
            DefaultExitCondition = new Condition(() => _elapsedTime > WaitTime);
        }
    
        public override void OnEnterState()
        {
            _elapsedTime = 0;
        }
        public override void OnUpdateState()
        {
            _elapsedTime += Time.deltaTime;
        }
    }
}