using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Weapons the player can have equipped.
/// </summary>
public enum WeaponType
{
    None,
    Sword,
    Bow
}

/// <summary>
/// Handles the player's weapon inventory (sword and arrows), the active weapon
/// and the attack input. Works as a small finite state machine driven by WeaponType.
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    [Header("Bow")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform arrowSpawnPoint;
    [SerializeField] private float shootCooldown = 0.5f; // Minimum time between two shots

    [Header("Sword")]
    [SerializeField] private Transform swordPoint;          // Centre of the sword hit area
    [SerializeField] private float swordRange = 0.5f;       // Radius of the hit area
    [SerializeField] private LayerMask enemyLayers;         // Layers that can be hit
    [SerializeField] private float swordCooldown = 0.5f;    // Minimum time between two slashes

    [Header("Animations (one controller per weapon)")]
    [SerializeField] private RuntimeAnimatorController unarmedController; // Base controller
    [SerializeField] private RuntimeAnimatorController swordController;   // Override: sword clips
    [SerializeField] private RuntimeAnimatorController bowController;     // Override: bow clips

    [Header("Starting Inventory (for testing)")]
    [SerializeField] private bool startWithSword = false;
    [SerializeField] private int startArrows = 0;

    // Raised every time the inventory or the active weapon changes (the HUD listens to it)
    public event Action InventoryChanged;

    public bool HasSword { get; private set; }
    public int Arrows { get; private set; }
    public WeaponType CurrentWeapon { get; private set; } = WeaponType.None;

    Animator animator;
    float lastAttackTime = -999f;

    void Start()
    {
        int selectedCharacterIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        animator = transform.GetChild(0).GetChild(selectedCharacterIndex).GetComponent<Animator>();

        if (startWithSword) { AddSword(); }
        if (startArrows > 0) { AddArrows(startArrows); }

        InventoryChanged?.Invoke();
    }

    // ---------- Pickups ----------

    /// <summary>
    /// Gives the sword to the player forever. Equips it if no weapon is active.
    /// </summary>
    public void AddSword()
    {
        HasSword = true;
        if (CurrentWeapon == WeaponType.None)
        {
            Equip(WeaponType.Sword);
        }
        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Adds arrows to the quiver. Equips the bow if no weapon is active.
    /// </summary>
    public void AddArrows(int amount)
    {
        Arrows += amount;
        if (CurrentWeapon == WeaponType.None)
        {
            Equip(WeaponType.Bow);
        }
        InventoryChanged?.Invoke();
    }

    // ---------- Input (PlayerInput -> Send Messages) ----------

    // Key 1: equip the sword
    void OnPrevious(InputValue value)
    {
        if (!value.isPressed) return;
        if (HasSword)
        {
            Equip(WeaponType.Sword);
        }
    }

    // Key 2: equip the bow
    void OnNext(InputValue value)
    {
        if (!value.isPressed) return;
        if (Arrows > 0)
        {
            Equip(WeaponType.Bow);
        }
    }

    void OnAttack(InputValue value)
    {
        if (!value.isPressed) return; // Only on press, not on release
        if (animator.GetBool("isClimbing")) return; // No attacks while climbing

        switch (CurrentWeapon)
        {
            case WeaponType.None:
                return; // Nothing to attack with

            case WeaponType.Bow:
                if (Arrows <= 0) return;
                if (Time.time < lastAttackTime + shootCooldown) return; // Too soon
                lastAttackTime = Time.time;
                animator.SetTrigger("Attack"); // Bow clip: its animation event calls ShootArrow()
                break;

            case WeaponType.Sword:
                if (Time.time < lastAttackTime + swordCooldown) return; // Too soon
                lastAttackTime = Time.time;
                animator.SetTrigger("Attack"); // Sword clip: its animation event calls SwordHit()
                break;
        }
    }

    // ---------- Called from animation events ----------

    /// <summary>
    /// Spawns an arrow. Called by PlayerAnimationEvents in the release frame of the shoot animation.
    /// </summary>
    public void ShootArrow()
    {
        if (Arrows <= 0) return;

        GameObject arrow = Instantiate(arrowPrefab, arrowSpawnPoint.position, Quaternion.identity);
        arrow.GetComponent<ArrowProjectile>().SetDirection(Mathf.Sign(transform.localScale.x));

        Arrows--;
        if (Arrows == 0)
        {
            // Out of arrows: switch to the sword if we have it, otherwise go unarmed
            Equip(HasSword ? WeaponType.Sword : WeaponType.None);
        }
        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Destroys every enemy inside the sword hit area.
    /// Called by PlayerAnimationEvents in the slash frame of the sword attack animation.
    /// </summary>
    public void SwordHit()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(swordPoint.position, swordRange, enemyLayers);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Destroy(hit.gameObject);
                //TODO: Add sound and particle effects for sword hit
            }
        }
    }

    // ---------- State change ----------

    private void Equip(WeaponType weapon)
    {
        if (CurrentWeapon == weapon) return;

        CurrentWeapon = weapon;
        UpdateAnimatorController();
        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Swaps the Animator Controller to the one of the active weapon. All of them share the same
    /// states (Idle, Run, Jump, Climb, Attack); only the clips change, so we keep the current state.
    /// </summary>
    private void UpdateAnimatorController()
    {
        RuntimeAnimatorController controller;
        switch (CurrentWeapon)
        {
            case WeaponType.Sword: controller = swordController; break;
            case WeaponType.Bow: controller = bowController; break;
            default: controller = unarmedController; break;
        }
        if (animator.runtimeAnimatorController == controller) return;

        if (!animator.isInitialized)
        {
            animator.runtimeAnimatorController = controller; // Nothing playing yet
            return;
        }

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        animator.runtimeAnimatorController = controller;

        if (state.IsName("Attack"))
        {
            animator.Play("Idle", 0, 0f); // Never continue an attack with another weapon
        }
        else
        {
            animator.Play(state.fullPathHash, 0, state.normalizedTime % 1f); // Same state, new clips
        }
    }

    // Draws the sword hit area in the Scene view when the Player is selected
    void OnDrawGizmosSelected()
    {
        if (swordPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(swordPoint.position, swordRange);
    }
}
