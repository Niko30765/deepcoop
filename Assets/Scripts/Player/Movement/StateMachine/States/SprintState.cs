using Attributes;

namespace Player.Movement.StateMachine.States
{
    [RegisterState]
    public class SprintState : PlayerState
    {
        public override PlayerStateType Type { get; protected set; } = PlayerStateType.Sprint;

        public SprintState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player) { }
    
        public override void Enter()
        {
            _player.SetMovementState(MovementState.Sprinting);
        }

        public override void Update()
        {
            if(!_player.IsOwner) return;

            _stateMachine.ChangeState(_player.DecideNextState());
        }
    }
}