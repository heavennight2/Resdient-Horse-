
using UnityEngine;
using UnityEngine.InputSystem;

public class HorseCameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Camera Settings")]
    public float distance = 5f;
    public float height = 1.5f;
    public float sensitivity = 0.2f;

    [Header("Vertical Limits")]
    public float minPitch = -10f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        if (player != null)
            yaw = player.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (player == null || Mouse.current == null)
            return;

        if (Time.timeScale == 0f)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (!Mouse.current.rightButton.isPressed)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();

            yaw += mouse.x * sensitivity;
            pitch -= mouse.y * sensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 target = player.position + Vector3.up * height;

        transform.position = target +
            rotation * new Vector3(0, 0, -distance);

        transform.LookAt(target);
    }
}
