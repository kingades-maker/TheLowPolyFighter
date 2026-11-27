using UnityEngine;
using UnityEngine.InputSystem;

public class FixedFollowCamera : MonoBehaviour
{
    [SerializeField] Transform target;          // Drag the Player here
    [SerializeField] float distance = 5f;
    [SerializeField] float height = 1.5f;       // Height of the orbit point above the player
    [SerializeField] float mouseSensitivity = 0.1f;
    [SerializeField] float minPitch = -30f;
    [SerializeField] float maxPitch = 60f;

    InputAction lookAction;
    float yaw;
    float pitch;

    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        Vector2 look = lookAction.ReadValue<Vector2>();

        yaw += look.x * mouseSensitivity;
        pitch -= look.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * height;

        transform.position = pivot - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}