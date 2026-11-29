using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;

    [Header("Blink Settings")]
    [SerializeField] private float blinkDuration = 0.2f;
    [SerializeField] private Color blinkColor = Color.red;

    [Header("Death Settings")]
    [SerializeField] private Vector2 deathKick = new Vector2(0f, 10f); // Little jump when dying
    [SerializeField] private Color deadColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private bool isVulnerable = true;
    private bool isAlive = true;
    private int currentHealth;

    public bool IsAlive => isAlive;

    // Other scripts (e.g. PostProcessFeedback) listen to these events
    public event Action Damaged;
    public event Action Died;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = transform.GetChild(0).GetChild(0).GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Spikes kill instantly (same rule as TileVania). We ask the Rigidbody2D,
        // so it works with any of the player's colliders.
        if (isAlive && rb.IsTouchingLayers(LayerMask.GetMask("Hazards")))
        {
            Die();
        }
    }

    /// <summary>
    /// Reduces the player's health by 1 and triggers the blinking effect if the player is vulnerable.
    /// If health reaches 0, the player dies.
    /// </summary>
    public void TakeDamage()
    {
        if (!isAlive || !isVulnerable) return;

        currentHealth--;
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Blink(4));
            Damaged?.Invoke();
        }
    }

    /// <summary>
    /// Stops the player and tells the GameSession, which takes a life and reloads the level.
    /// </summary>
    private void Die()
    {
        if (!isAlive) return;
        isAlive = false;

        StopAllCoroutines();
        spriteRenderer.color = deadColor;

        // No more input: movement and combat stop listening
        GetComponent<PlayerInput>().enabled = false;
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerCombat>().enabled = false;
        rb.gravityScale = 1f;
        rb.linearVelocity = deathKick;

        Died?.Invoke();
        FindAnyObjectByType<GameSession>().ProcessPlayerDeath();
    }

    /// <summary>
    /// Makes the player blink for a specified number of times to indicate invulnerability.
    /// During this time, the player cannot take damage.
    /// </summary>
    /// <param name="numberOfBlinks"></param>
    /// <returns></returns>
    private IEnumerator Blink(int numberOfBlinks)
    {
        isVulnerable = false; // Make the player invulnerable during blinking

        do
        {
            spriteRenderer.color = blinkColor; // Change to blink color
            yield return new WaitForSeconds(blinkDuration);
            spriteRenderer.color = Color.white; // Change back to original color
            yield return new WaitForSeconds(blinkDuration);
            numberOfBlinks--;
        } while (numberOfBlinks > 0);

        isVulnerable = true; // Make the player vulnerable again after blinking
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }
}
