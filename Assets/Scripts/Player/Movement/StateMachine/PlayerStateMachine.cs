using System;
using System.Linq;
using NUnit.Framework;
using Player.Movement.StateMachine.States;

namespace Player.Movement.StateMachine
{
    public enum PlayerStateType
    {
        Idle,
        Move,
        Sprint
    }

    public class PlayerStateMachine
    {
        public PlayerState CurrentState { get; private set; }

        public void Initalize(PlayerState startState, Player player)
        {
            CurrentState = startState;
            CurrentState.Enter();
        }

        public void ChangeState(PlayerState newState)
        {
            CurrentState.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        public void UpdateState()
        {
            CurrentState.Update();
        }
    }
}
