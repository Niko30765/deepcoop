using Attributes;
using UnityEngine;

namespace Player.Movement.StateMachine.States
{
    [RegisterState]
    public class MoveState : PlayerState
    {
        public override PlayerStateType Type { get; protected set; } = PlayerStateType.Move;

        public MoveState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player) { }
    
        public override void Enter()
        {
            _player.SetMovementState(MovementState.Walking);
        }

        public override void Update()
        {
            _stateMachine.ChangeState(_player.DecideNextState());
        }
    }
}