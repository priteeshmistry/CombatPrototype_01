using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator; 

    [Header("Combat Stats")]
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    private float lastAttackTime = 0f;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>(); 
        
        if (player == null) 
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null) player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        PlayerStats pStats = player.GetComponent<PlayerStats>();
        if (pStats != null && !pStats.enabled)
        {
            agent.isStopped = true;
            if (animator != null) animator.SetFloat("Speed", 0f); 
            return; 
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;
            agent.updateRotation = false; // NEW: Rip the steering wheel away from the AI

            if (animator != null) animator.SetFloat("Speed", 0f); 

            // Now our custom rotation code has 100% control
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; 
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);
            }
            
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                StartAttack();
            }
        }
        else
        {
            agent.isStopped = false;
            agent.updateRotation = true; // NEW: Give the steering wheel back to the AI to run
            agent.SetDestination(player.position);
            
            if (animator != null) animator.SetFloat("Speed", agent.velocity.magnitude); 
        }
    }

    void StartAttack()
    {
        Debug.Log("ENEMY SWINGS!");
        lastAttackTime = Time.time;
        
        if (animator != null) animator.SetTrigger("Attack");

        // Notice there is NO damage dealt here anymore. 
        // We will tie the damage to the Animation Event in the next step.
    }
    // The Animation Event will trigger this specific method
    public void DealDamage()
    {
        if (player == null) return;

        // Failsafe: Only deal damage if the player is still actually within range 
        // when the fist lands. This allows the player to dodge backward to escape the hit!
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= attackRange + 0.5f) 
        {
            PlayerStats pStats = player.GetComponent<PlayerStats>();
            if (pStats != null)
            {
                pStats.TakeDamage(1); // Or whatever damage amount you want
            }
        }
    }
}