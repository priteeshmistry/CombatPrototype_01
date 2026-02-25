using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 5;
    private int currentHealth;

    public PlayerMovement movement;
    private Animator animator; // NEW: The puppet strings

    void Start()
    {
        currentHealth = maxHealth;
        if (movement == null) movement = GetComponent<PlayerMovement>();
        animator = GetComponentInChildren<Animator>(); // NEW: Find the Animator
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; 

        currentHealth -= damage;
        Debug.Log("PLAYER BLEEDS! Health left: " + currentHealth);

        if (animator != null) 
        {
            animator.ResetTrigger("Attack"); // THE FIX: Wipe any pending attacks
            animator.SetTrigger("Hit");
        }

        CombatSystem combat = GetComponent<CombatSystem>();
        if (combat != null) 
        {
            combat.EndAttack(); 
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("YOU DIED. GAME OVER.");
        
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (movement != null) movement.enabled = false;
        
        CombatSystem combat = GetComponent<CombatSystem>();
        if (combat != null) 
        {
            combat.StopAllCoroutines(); 
            combat.enabled = false;
        }

        // Optional: Trigger a "Death" animation here instead if you have one
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers) r.material.color = Color.red;

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false; 

        this.enabled = false; 
    }
}