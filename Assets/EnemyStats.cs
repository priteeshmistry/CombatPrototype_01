using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private int health = 3; 
    private Rigidbody rb;
    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
    }

    public void TakeDamage(int damage, Vector3 knockback)
    {
        // 1. Prevent beating a dead horse
        if (health <= 0) return; 

        health -= damage;
        
        // 2. Clamp the health so it never goes negative
        if (health < 0) health = 0; 
        Debug.Log("Enemy Hit! Health left: " + health);

        if (animator != null) animator.SetTrigger("Hit"); 

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // 3. THE FIX: Terminate any currently running knockbacks so they don't overlap and crash the physics
            StopAllCoroutines(); 
            StartCoroutine(ApplyKnockback(knockback));
        }
    }

    IEnumerator ApplyKnockback(Vector3 knockback)
    {
        if (agent != null) agent.enabled = false;
        
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        
        knockback.y = 0; // Keep the push perfectly flat so they don't ramp off the floor
        rb.AddForce(knockback, ForceMode.Impulse);

        yield return new WaitForSeconds(0.5f);

        // 4. THE FIX: Safety check. Only set velocity if the body is still physically active.
        if (!rb.isKinematic) 
        {
            rb.linearVelocity = Vector3.zero;
        }
        
        rb.isKinematic = true; 
        
        if (agent != null && health > 0) 
        {
            agent.enabled = true;
        }
    }

    void Die()
    {
        Debug.Log("ENEMY SLAIN");
        if (agent != null) agent.enabled = false; // Dead men don't walk
        
        GetComponent<Renderer>().material.color = Color.black;
        transform.localScale = Vector3.one * 0.5f;
        Destroy(gameObject, 2f);
    }
}