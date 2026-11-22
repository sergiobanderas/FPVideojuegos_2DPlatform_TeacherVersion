using UnityEngine;

/// <summary>
/// A collectable weapon in the level: the sword (forever) or a pack of arrows.
/// Needs a Collider2D marked as Is Trigger.
/// </summary>
public class WeaponPickup : MonoBehaviour
{
    enum PickupType
    {
        Sword,
        Arrows
    }

    [SerializeField] private PickupType pickupType = PickupType.Sword;
    [SerializeField] private int arrowAmount = 5; // Only used by arrow pickups

    [Header("Floating effect")]
    [SerializeField] private float bobHeight = 0.15f; // How far it moves up and down
    [SerializeField] private float bobSpeed = 3f;     // How fast it moves

    Vector3 startPosition;
    bool collected = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Float up and down so the player notices the pickup
        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + new Vector3(0f, offset, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return; // The player has several colliders: only collect once
        if (!other.CompareTag("Player")) return;

        PlayerCombat combat = other.GetComponent<PlayerCombat>();
        if (combat == null) return;

        collected = true;
        switch (pickupType)
        {
            case PickupType.Sword:
                combat.AddSword();
                break;
            case PickupType.Arrows:
                combat.AddArrows(arrowAmount);
                break;
        }

        //TODO: Add sound and particle effects for the pickup
        Destroy(gameObject);
    }
}
