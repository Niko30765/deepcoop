using System.Collections.Generic;
using System.Linq;
using Player.Input;
using Player.Movement;
using Player.Movement.StateMachine;
using Player.Movement.StateMachine.States;
using Unity.Netcode;

namespace Player
{
    public class Player : NetworkBehaviour
    {
        // * ---------- Public Fields ---------- *
        public Dictionary<PlayerStateType, PlayerState> States { get; private set; }


        // * ---------- Private Fields ---------- *
        // This variable is used to sync StateMachine's because it's only on the owner's clients
        private NetworkVariable<PlayerStateType> _currentState = new NetworkVariable<PlayerStateType>(
                default, 
                NetworkVariableReadPermission.Everyone, 
                NetworkVariableWritePermission.Server);


        // * ---------- Properties ---------- *
        public PlayerStateMachine StateMachine { get; private set; }
        public PlayerController Controller { get; private set; }
        public InputManager Input { get; private set; }


        // * ---------- Unity Methods ---------- *
        public override void OnNetworkSpawn()
        {
            Controller = GetComponent<PlayerController>();
            Input = GetComponent<InputManager>();

            if (IsOwner)
            {
                InitStateMachine();
            }
            else
            {
                if(Controller != null) Controller.enabled = false;
                if(Input != null) Input.enabled = false;

                _currentState.OnValueChanged += OnStateChanged;
            }
        }

        public override void OnNetworkDespawn()
        {
            _currentState.OnValueChanged -= OnStateChanged;
        }

        private void Update()
        {
            if (!IsOwner) return;

            StateMachine.UpdateState();

            if(StateMachine.CurrentState.Type != _currentState.Value)
                UpdateStateServerRpc(StateMachine.CurrentState.Type);

            UnityEngine.Debug.Log($"Current State: {StateMachine.CurrentState.Type}");
        }


        // * ---------- Public Methods ---------- *
        public PlayerState DecideNextState()
        {
            bool isMoving = Input.MoveInput.sqrMagnitude > 0.01f;
            bool isSprinting = Input.SprintPressed;

            if (!isMoving) return States[PlayerStateType.Idle];
            if (isSprinting) return States[PlayerStateType.Sprint];

            return States[PlayerStateType.Move];
        }

        public void SetMovementState(MovementState state)
        {
            Controller.MovementState = state;
        }

        // * ---------- Private Methods ---------- *
        private void InitStateMachine()
        {
            StateMachine = new PlayerStateMachine();

            // Create all states and add them to the dictionary
            List<PlayerState> statesList = PlayerStateFactory.CreateAllStates(StateMachine, this);
            States = statesList.ToDictionary(s => s.Type, s => s);

            StateMachine.Initalize(States[PlayerStateType.Idle], this);

            UpdateStateServerRpc(StateMachine.CurrentState.Type);
        }

        private void OnStateChanged(PlayerStateType previousState, PlayerStateType newState)
        {
            
        }
        
        [ServerRpc] private void UpdateStateServerRpc(PlayerStateType newState)
        {
            _currentState.Value = newState;
        }
    }
}