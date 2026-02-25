using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The Player to chase
    public float smoothSpeed = 0.125f; // Lower = smoother, Higher = snappier
    public Vector3 offset; // The distance to keep from the player

    void LateUpdate()
    {
        // Safety check: If player is dead/missing, don't crash
        if (target == null) return;

        // 1. Calculate where the camera WANTS to be
        Vector3 desiredPosition = target.position + offset;

        // 2. Smoothly slide from current position to desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // 3. Apply the position
        transform.position = smoothedPosition;

        // 4. Force the camera to look at the player's head
        transform.LookAt(target);
    }
}