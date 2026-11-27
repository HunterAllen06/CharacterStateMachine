using HunterAllen.StateMachine;
using UnityEngine;

namespace HunterAllen.CharacterStateMachine
{
    public class CharacterState_Animation : CharacterState
    {
        Animator _animator;

        public CharacterState_Animation(ICharacterStateMachine context, Animator animator) : base(context)
        {
            _animator = animator;
        }

        public void SetBool(string boolString, bool state) => _animator.SetBool(boolString, state);
        public void SetTrigger(string trigger) => _animator.SetTrigger(trigger);
    }
}