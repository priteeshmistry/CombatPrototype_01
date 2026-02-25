using UnityEngine;

public class EnemyAnimationBridge : MonoBehaviour
{
    private EnemyAI ai;

    void Start()
    {
        // Find the AI brain on the parent object
        ai = GetComponentInParent<EnemyAI>();
    }

    // The Animation Event will call this, which tells the brain to deal damage
    public void DealDamage()
    {
        if (ai != null) ai.DealDamage();
    }
}