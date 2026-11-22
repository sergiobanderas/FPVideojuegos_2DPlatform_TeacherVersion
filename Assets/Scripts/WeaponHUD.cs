using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the player's weapons in the top-left corner:
/// one slot for the sword, one slot for the bow with the arrow count,
/// and highlights the active weapon. Updates only when PlayerCombat raises InventoryChanged.
/// </summary>
public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private PlayerCombat playerCombat;

    [Header("Sword slot")]
    [SerializeField] private GameObject swordSlot;
    [SerializeField] private Image swordBackground;

    [Header("Bow slot")]
    [SerializeField] private GameObject bowSlot;
    [SerializeField] private Image bowBackground;
    [SerializeField] private Text arrowCountText;

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(1f, 0.83f, 0.3f, 0.85f);  // Gold: weapon in hand
    [SerializeField] private Color inactiveColor = new Color(0f, 0f, 0f, 0.55f);     // Dark: weapon stored

    void OnEnable()
    {
        playerCombat.InventoryChanged += Refresh; // Subscribe to the event
        Refresh();
    }

    void OnDisable()
    {
        playerCombat.InventoryChanged -= Refresh; // Always unsubscribe
    }

    private void Refresh()
    {
        // Show only the weapons the player owns
        swordSlot.SetActive(playerCombat.HasSword);
        bowSlot.SetActive(playerCombat.Arrows > 0);

        arrowCountText.text = "x" + playerCombat.Arrows;

        // Highlight the active weapon
        swordBackground.color = playerCombat.CurrentWeapon == WeaponType.Sword ? activeColor : inactiveColor;
        bowBackground.color = playerCombat.CurrentWeapon == WeaponType.Bow ? activeColor : inactiveColor;
    }
}
