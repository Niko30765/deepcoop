using Attributes;
using Player.Input;
using Unity.Netcode;
using UnityEngine;

namespace Player.Movement
{
    public enum MovementState
    {
        Walking,
        Crouching,
        Sprinting
    }

    [OwnerOnly]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : NetworkBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float sprintSpeed = 4f;
        [SerializeField] private float crouchSpeed = 1f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpForce = 5f;

        [Header("Smoothness")]
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float deceleration = 8f;


        // * ---------- Private Fields ---------- *
        private float _moveSpeed = 2f;
        private float _yVelocity;
        private bool _isJumping;
        private Vector2 _moveInput;
        private Vector3 _moveDirection;
        private Vector3 _currentHorizontalVelocity;
        private Camera _camera;
        private InputManager _input;
        private CharacterController _controller;


        // * ---------- Properties ---------- *
        public bool IsGrounded => _controller.isGrounded;

        public InputManager Input => _input;
        public Camera PlayerCamera => _camera;

        public Vector3 MoveDirection => _moveDirection;

        public MovementState MovementState { get; set; }


        // * ---------- Unity Methods ---------- *
        public override void OnNetworkSpawn()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<InputManager>();

            // Enable the camera and the camera controller if they exist only on the owning client
            // For example if we have our own player, we can enable camera only for us if we are the owner of the player
            // then we are the owner of the camera too, I mean our local machine is owner of the player and the camera 
            _camera = GetComponentInChildren<Camera>();
            if(_camera != null)
                _camera.enabled = IsOwner;

            // The same goes for the camera controller
            CameraController _cameraController = _camera.GetComponent<CameraController>();
            if(_cameraController != null)
            {
                // Initialize the camera controller with the player's transform so the Camera can rotate the player
                _cameraController.init(transform);
                _cameraController.enabled = IsOwner;
            }
        }

        private void Update()
        {
            if(!IsOwner) return;
            
            // Get movement input from the InputManager component
            _moveInput = Input.MoveInput;
            _isJumping = Input.JumpPressed;

            UpdateMovementState();
            MovementHandler();
            JumpHandler();
        }


        // * ---------- Private Methods ---------- *
        private void JumpHandler()
        {
            if(_controller.isGrounded && _isJumping)
            {
                _yVelocity = jumpForce;
                Input.ConsumeJump(); // Consume the jump input to prevent continuous jumping
            }
        }

        private void MovementHandler()
        {
            // Get the forward and right directions relative to the player's orientation
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            // Normalize the vectors to ensure consistent movement speed in all directions
            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();

            Vector3 targetVelocity = (right * -_moveInput.x + forward * _moveInput.y).normalized * _moveSpeed;

            float smoothFactor = targetVelocity.magnitude > 0 ? acceleration : deceleration;

            _currentHorizontalVelocity = Vector3.Lerp(_currentHorizontalVelocity, targetVelocity, smoothFactor * Time.deltaTime);

            if(_controller.isGrounded && _yVelocity < 0)
                _yVelocity = -2f;

            // Apply gravity to the player's movement
            _yVelocity += gravity * Time.deltaTime;

            // Calculate the movement velocity based on the player's movement direction and speed
            Vector3 finalVelocity = _currentHorizontalVelocity;
            finalVelocity.y = _yVelocity;

            // Just move the player using the CharacterController component
            _controller.Move(finalVelocity * Time.deltaTime);

            // Calculate the movement direction based on input and player orientation
            _moveDirection = _currentHorizontalVelocity.normalized;
        }

        private void UpdateMovementState()
        {
            switch (MovementState)
            {
                case MovementState.Walking:
                    _moveSpeed = walkSpeed;
                    break;
                case MovementState.Crouching:
                    _moveSpeed = crouchSpeed;
                    break;
                case MovementState.Sprinting:
                    _moveSpeed = sprintSpeed;
                    break;
            }
        }
    }
}
