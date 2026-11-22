using UnityEngine;

/// <summary>
/// Lives next to the Animator (Character1) and forwards animation events
/// to the scripts on the Player parent object.
/// </summary>
public class PlayerAnimationEvents : MonoBehaviour
{
    PlayerCombat combat;

    void Awake()
    {
        combat = GetComponentInParent<PlayerCombat>();
    }

    // Called from the animation event in the "PlayerShootArrow" clip
    public void ShootArrow()
    {
        combat.ShootArrow();
    }

    // Called from the animation event in the "PlayerSwordAttack" clip (slash frame)
    public void SwordHit()
    {
        combat.SwordHit();
    }
}
