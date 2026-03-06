using Attributes;
using UnityEngine;

[OwnerOnly]
public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float mouseSensivity = 3f;
    [SerializeField] private float yMin = -90f;
    [SerializeField] private float yMax = 90f;


    // * ---------- Private Fields ---------- *
    private float _xRotation = 0f;
    private Transform _playerTransform;


    // * ---------- Unity Methods ---------- *
    private void LateUpdate()
    {
        if(_playerTransform == null) return;

        // float yPos = _playerTransform.position.y + cameraHeight;
        // Vector3 targetPos = new Vector3(_playerTransform.position.x, yPos, _playerTransform.position.z);
        // transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        float mouseX = Input.GetAxis("Mouse X") * mouseSensivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensivity;

        // Rotate the player to the camera direction
        _playerTransform.Rotate(Vector3.up * mouseX);

        // Rotate the camera
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, yMin, yMax);

        // transform.rotation = Quaternion.Euler(_xRotation, _playerTransform.eulerAngles.y, 0);
        transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
    }


    // * ---------- Public Methods ---------- *
    public void init(Transform PlayerTransform)
    {
        _playerTransform = PlayerTransform;

        Debug.Log("Camera initialized with player transform: " + _playerTransform.name);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}