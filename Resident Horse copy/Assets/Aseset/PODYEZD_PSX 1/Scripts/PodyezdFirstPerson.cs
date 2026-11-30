using UnityEngine;

/// Minimal first-person walker for the demo scene. Uses the legacy Input Manager.
[RequireComponent(typeof(CharacterController))]
public class PodyezdFirstPerson : MonoBehaviour
{
    public Transform cam;
    public float walkSpeed = 2.2f;
    public float mouseSensitivity = 2f;
    public float gravity = 12f;

    CharacterController controller;
    float pitch;
    float verticalSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivity, 0f);
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        verticalSpeed = controller.isGrounded ? -2f : verticalSpeed - gravity * Time.deltaTime;
        Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        controller.Move((Vector3.ClampMagnitude(move, 1f) * walkSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }
}
