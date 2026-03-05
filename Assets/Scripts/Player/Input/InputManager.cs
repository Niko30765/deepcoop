using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Player.Input
{
    public class InputManager : MonoBehaviour
    {
        private PlayerInputActions _inputActions;

        public Vector2 MoveInput { get; private set; }
        public bool JumpPressed { get; private set; }

        private void Awake()
        {
            _inputActions = new PlayerInputActions();

            _inputActions.Player.Jump.performed += OnJump;
            _inputActions.Player.Movement.performed += OnMove;
            _inputActions.Player.Movement.canceled += OnMoveCanceled;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            MoveInput = Vector2.zero;
        }

        private void OnEnable()
        {
            _inputActions.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Disable();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            JumpPressed = true;
        }

        public void ConsumeJump()
        {
            JumpPressed = false;
        }
    }
}