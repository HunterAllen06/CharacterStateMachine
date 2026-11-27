using HunterAllen.StateMachine;
using HunterAllen.CharacterStateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Idle : CharacterState
    {
        public CharacterState_Idle(ICharacterStateMachine context) : base(context)
        {
            DefaultExitCondition = new Condition(() => false);
        }
    }
}