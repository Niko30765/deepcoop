using UnityEngine;

namespace Player.Movement.FSM.States
{
    public class MoveState : PlayerState
    {
        public override PlayerStateType Type { get; protected set; } = PlayerStateType.Move;

        public MoveState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player) { }
    
        public override void Enter()
        {
            _player.Controller.MoveSpeed = _player.Controller.WalkSpeed;
        }

        public override void Update()
        {
            if(!_player.IsOwner) return;

            if(_player.Controller.MoveInput == Vector2.zero)
            {
                _stateMachine.ChangeState(_player.States[PlayerStateType.Idle]);
            }
            else
            {
                _player.Controller.MoveSpeed = _player.Controller.WalkSpeed;
            }
        }
    }
}