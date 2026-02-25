using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public PlayerMovement movement;
    public WeaponHitbox weapon;

    private bool isAttacking = false;

    void Start()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (movement == null) movement = GetComponent<PlayerMovement>();
        if (weapon == null) Debug.LogError("ASSIGN THE WEAPON HITBOX!");
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && !isAttacking)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        isAttacking = true;
        if (movement != null) movement.canMove = false; 

        if (animator != null) animator.SetTrigger("Attack");
    }

    // --- THESE WILL BE TRIGGERED BY THE ANIMATION ITSELF ---

    public void EnableWeaponHitbox()
    {
        if (weapon != null) weapon.EnableHitbox();
    }

    public void DisableWeaponHitbox()
    {
        if (weapon != null) weapon.DisableHitbox();
    }

    public void EndAttack()
    {
        if (weapon != null) weapon.DisableHitbox(); // Failsafe
        if (movement != null) movement.canMove = true; 
        isAttacking = false;
    }
}