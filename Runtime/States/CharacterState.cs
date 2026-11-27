using System;
using HunterAllen.StateMachine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState : BaseState
    {
        protected ICharacterStateMachine _context;

        public CharacterState(ICharacterStateMachine context)
        {
            _context = context;    
        }
        public CharacterState(ICharacterStateMachine context, Condition defaultExitCondition) : base(defaultExitCondition)
        {
            _context = context;    
        }
        public CharacterState(ICharacterStateMachine context, Func<bool> defaultExitCondition) : base(defaultExitCondition)
        {
            _context = context;    
        }
    }
}