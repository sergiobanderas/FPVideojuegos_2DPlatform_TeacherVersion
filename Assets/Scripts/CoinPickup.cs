using UnityEngine;

/// <summary>
/// A coin: adds points to the GameSession and plays a sound when the player touches it.
/// Needs a Collider2D marked as Is Trigger.
/// </summary>
public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;
    [SerializeField] int pointsForCoinPickup = 100;

    bool wasCollected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // The player has several colliders: collect only once
        if (wasCollected || !other.CompareTag("Player")) return;

        wasCollected = true;
        FindAnyObjectByType<GameSession>().AddToScore(pointsForCoinPickup);
        // PlayClipAtPoint creates a temporary AudioSource, so the sound plays even after Destroy
        AudioSource.PlayClipAtPoint(coinPickupSFX, Camera.main.transform.position);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
