using System.Collections.Generic;
using System.Linq;
using Player.Input;
using Player.Movement;
using Player.Movement.FSM;
using Player.Movement.FSM.States;
using Unity.Netcode;
using UnityEngine;

namespace Player
{
    public class Player : NetworkBehaviour
    {
        // * Components
        public PlayerStateMachine StateMachine { get; private set; }
        public PlayerController Controller { get; private set; }
        public InputManager Input { get; private set; }


        // * Variables
        public Dictionary<PlayerStateType, PlayerState> States { get; private set; }
        

        // * Network Variables
        // This variable is used to sync StateMachine's because it's only on the owner's clients
        private NetworkVariable<PlayerStateType> _currentState = new NetworkVariable<PlayerStateType>(
                default, 
                NetworkVariableReadPermission.Everyone, 
                NetworkVariableWritePermission.Server);

        private PlayerStateType _lastCurrentState;


        // * Unity Methods/Network Methods
        public override void OnNetworkSpawn()
        {
            if (!IsOwner) return;

            InitStateMachine();

            Controller = GetComponent<PlayerController>();
            Input = GetComponent<InputManager>();

            if (!IsOwner)
            {
                Controller.enabled = false;
                Input.enabled = false;
            }
        }

        private void Update()
        {
            UpdateStateMachine();
        }


        // * State Machine Methods
        private void UpdateStateMachine(bool debug = false)
        {
            if(!IsOwner) return;

            StateMachine.UpdateState();

            if(_currentState.Value != _lastCurrentState)
            {
                _lastCurrentState = _currentState.Value;
                UpdateStateServerRpc(StateMachine.CurrentState.Type);
            }

            if(debug)
                Debug.Log($"Current State: {StateMachine.CurrentState.Type}");
        }

        private void InitStateMachine()
        {
            StateMachine = new PlayerStateMachine();

            // Create all states and add them to the dictionary
            List<PlayerState> statesList = PlayerStateFactory.CreateAllStates(StateMachine, this);
            States = statesList.ToDictionary(s => s.Type, s => s);

            StateMachine.Initalize(States[PlayerStateType.Idle], this);

            UpdateStateServerRpc(StateMachine.CurrentState.Type);
        }


        // * Network Methods
        [ServerRpc] private void UpdateStateServerRpc(PlayerStateType newState)
        {
            _currentState.Value = newState;
        }
    }
}