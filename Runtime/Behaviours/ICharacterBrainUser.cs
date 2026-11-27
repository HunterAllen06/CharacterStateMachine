namespace HunterAllen.CharacterStateMachine
{
    public interface ICharacterBrainUser
    {
        public CharacterBrain Brain { get; set; }
        
        internal void Initialize(CharacterBrain brain)
        {
            Brain = brain;
            brain.AddUser(this);
            _Initialize(brain);
        }
        public void _Initialize(CharacterBrain brain);
        public void Update();
    }
}