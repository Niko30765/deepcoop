using System;
using UnityEngine;

namespace Player.Movement.FSM.States
{
    public class IdleState : PlayerState
    {
        public override PlayerStateType Type { get; protected set; } = PlayerStateType.Idle;

        public IdleState(PlayerStateMachine stateMachine, Player player) : base(stateMachine, player) { }

        public override void Update()
        {
            if(!_player.IsOwner) return;
            
            if(_player.Controller.MoveInput != Vector2.zero)
            {
                _stateMachine.ChangeState(_player.States[PlayerStateType.Move]);
            }
        }
    }
}