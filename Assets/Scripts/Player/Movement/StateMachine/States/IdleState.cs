using Attributes;

namespace Player.Movement.StateMachine.States
{
    [RegisterState]
    public class IdleState : PlayerState
    {
        public override PlayerStateType Type { get; protected set; } = PlayerStateType.Idle;

        public IdleState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player) { }

        public override void Update()
        {
            if(!_player.IsOwner) return;

            _stateMachine.ChangeState(_player.DecideNextState());
        }
    }
}