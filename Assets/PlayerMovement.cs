using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Setup")]
    public CharacterController controller;
    public Transform playerCamera;
    public Animator animator;

    [Header("God of War Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float mouseSensitivity = 100f;
    
    [Header("Dodge Settings")]
    [SerializeField] private float dodgeSpeed = 12f;
    [SerializeField] private float dodgeDuration = 0.25f;
    [SerializeField] private float dodgeCooldown = 1f;

    // SMOOTHING
    
    [SerializeField] private float speedSmoothTime = 0.1f;

    private float speedSmoothVelocity;
    private float currentSpeed;
    private float xRotation = 0f;
    private Vector3 velocity; 
    
    // STATE
    public bool canMove = true; 
    public bool isDodging = false; // NEW: Tracks dodge state
    private float lastDodgeTime = -100f; // Start ready to dodge

    void Start()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (playerCamera == null) playerCamera = Camera.main.transform;
        if (animator == null) animator = GetComponentInChildren<Animator>();
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleCameraLook();
        
        // 1. Check for Dodge Input FIRST
        if (Input.GetKeyDown(KeyCode.Space) && canMove && !isDodging && Time.time >= lastDodgeTime + dodgeCooldown)
        {
            StartCoroutine(PerformDodge());
        }

        HandleMovement();
        ApplyGravity();
    }

    void HandleCameraLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -45f, 45f);

        if (playerCamera != null) playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(x, 0f, z).normalized;

        float targetSpeed = 0f;
        
        // Only calculate normal movement if we aren't actively dodging
        if (canMove && !isDodging)
        {
            float moveSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            if (inputDir.magnitude >= 0.1f) targetSpeed = moveSpeed;
        }

        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedSmoothVelocity, speedSmoothTime);

        if (controller != null && !isDodging)
        {
            Vector3 move = transform.right * x + transform.forward * z;
            
            if (inputDir.magnitude < 0.1f) move = transform.forward * 0; 
            else move = move.normalized;

            controller.Move(move * currentSpeed * Time.deltaTime);
        }

        if (animator != null && !isDodging)
        {
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    IEnumerator PerformDodge()
    {
        isDodging = true;

        // 1. Calculate direction before locking inputs
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 dodgeDir = (transform.right * x + transform.forward * z).normalized;

        // If standing still, default to a backward hop
        if (dodgeDir.magnitude < 0.1f)
        {
            dodgeDir = -transform.forward;
        }

        // 2. Trigger Animation (It will do nothing right now, but it's wired for later)
        if (animator != null) animator.SetTrigger("Dodge");

        // 3. Force the movement over time
        float startTime = Time.time;
        while (Time.time < startTime + dodgeDuration)
        {
            controller.Move(dodgeDir * dodgeSpeed * Time.deltaTime);
            yield return null; // Wait for the next frame
        }

        // 4. Reset and start cooldown
        isDodging = false;
        lastDodgeTime = Time.time;
    }
}