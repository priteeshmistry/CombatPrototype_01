using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Drag your PLAYER here

    [Header("Settings")]
    public Vector3 offset = new Vector3(0.8f, 1.8f, -2.5f); // Right shoulder view
    public float smoothSpeed = 10f;
    public float mouseSensitivity = 2f;

    private float pitch = 0f;
    private float yaw = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        // Align rotation with player at start
        if(target != null) yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Mouse Input
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -30f, 60f); // Don't flip over head

        // 2. Rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        // 3. Position (The "Shoulder" Offset)
        // We rotate the offset so it stays behind the player
        Vector3 desiredPosition = target.position + rotation * offset;
        
        // 4. Smooth Follow (This kills the jitter)
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.rotation = rotation;

        // 5. Rotate Player Body to face Camera (Optional - Kratos does this)
        target.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}