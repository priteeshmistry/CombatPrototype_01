using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    public int damage = 1;
    public float knockbackForce = 10f;
    private Collider hitboxCollider;

    void Start()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.enabled = false; // Weapon is harmless by default
    }

    public void EnableHitbox() { hitboxCollider.enabled = true; }
    public void DisableHitbox() { hitboxCollider.enabled = false; }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyStats enemy = other.GetComponent<EnemyStats>();
            if (enemy != null)
            {
                // Calculate push direction away from the player
                Vector3 pushDirection = (other.transform.position - transform.root.position).normalized;
                pushDirection.y = 0; // Don't launch them into the air

                enemy.TakeDamage(damage, pushDirection * knockbackForce);
                
                // Optional: You can call your camera shake here if you want it tied to the physical hit
            }
        }
    }
}