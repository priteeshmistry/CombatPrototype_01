using UnityEngine;

public class Spinner : MonoBehaviour
{
    // This variable will show up in the Inspector because of [SerializeField]
    [SerializeField] private float rotateSpeed = 100f;

    void Update()
    {
        // Rotating on the Y axis (Green arrow)
        // Time.deltaTime makes it smooth on all computers
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }
}