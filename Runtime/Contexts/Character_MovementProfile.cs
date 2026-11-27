namespace HunterAllen.CharacterStateMachine
{
    [System.Serializable]
    public struct Character_MovementProfile
    {
        public float Speed;
        public float TurnSpeed;
        public float Acceleration;
        
        public Character_MovementProfile(float speed, float turnSpeed, float acceleration)
        {
            Speed = speed;
            TurnSpeed = turnSpeed;
            Acceleration = acceleration;
        }
    }
}