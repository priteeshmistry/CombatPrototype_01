using UnityEngine;

public class AnimationBridge : MonoBehaviour
{
    private CombatSystem combat;

    void Start()
    {
        // Find the combat system on the parent object
        combat = GetComponentInParent<CombatSystem>();
    }

    // The Animation Events will trigger these
    public void EnableWeaponHitbox() { if (combat != null) combat.EnableWeaponHitbox(); }
    public void DisableWeaponHitbox() { if (combat != null) combat.DisableWeaponHitbox(); }
    public void EndAttack() { if (combat != null) combat.EndAttack(); }
}