using UnityEngine;

namespace Player.Movement.FSM.States
{
    public abstract class PlayerState
    {
        public abstract PlayerStateType Type { get; protected set; }

        protected PlayerStateMachine _stateMachine;
        protected Player _player;

        protected PlayerState(PlayerStateMachine stateMachine, Player player)
        {
            _stateMachine = stateMachine;
            _player = player;
        }

        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Update() { }
    }
}