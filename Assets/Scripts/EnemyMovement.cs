using System;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float wallCheckDistance = 0.5f; // Distance to check for walls
    [SerializeField] float groundCheckDistance = 1f; // Distance to check for ground
    [SerializeField] float groundCheckOffset = 0.1f; // Offset for ground check
    [SerializeField] bool enemyDetection = false;

    [Header("Stomp")]
    [SerializeField] float stompBounce = 15f; // Upward speed given to the player after a stomp

    Rigidbody2D rb;
    Collider2D myCollider;
    bool isDead = false;

    enum facing
    {
        Left,
        Right
    }
    
    [SerializeField] facing startDirection = facing.Right;

    int direction = 1; // 1 for right, -1 for left

    void Start()
    {
        if (startDirection == facing.Left)
        {
            TurnAround();
        }

        rb = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (IsTouchingWall() || IsAtEdge() )
        {
            TurnAround();
        }

       rb.linearVelocity = new Vector2(moveSpeed * direction, 0f);
    }


    private bool IsAtEdge()
    {
        Vector2 origin = rb.position + new Vector2(groundCheckOffset * direction, 0f);

        Debug.DrawRay(origin, Vector2.down * groundCheckDistance, Color.blue);

        // Check for ground using a raycast
        return !Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, LayerMask.GetMask("Ground"));
    }

    /// <summary>
    /// Checks if the enemy is touching a wall in the direction it is moving
    /// </summary>
    /// <returns></returns>
    private bool IsTouchingWall()
    {
        Vector2 origin = rb.position;
        Vector2 rayDirection = Vector2.right * direction;

        Debug.DrawRay(origin, rayDirection * wallCheckDistance, Color.red);

        // Check for walls using a raycast
        return Physics2D.Raycast(origin, rayDirection, wallCheckDistance, LayerMask.GetMask("Ground"));


    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return; // Already stomped this frame (the player has two colliders)

        if (other.CompareTag("Enemy") && enemyDetection)
        {
            TurnAround();
        }

        if (other.CompareTag("Player"))
        {
            if (IsStompedBy(other))
            {
                other.GetComponent<PlayerMovement>().Bounce(stompBounce);
                Die();
            }
            else
            {
                other.GetComponent<PlayerHealth>().TakeDamage();
            }
        }
    }

    /// <summary>
    /// A stomp is when the player is falling and its feet were above the centre of the enemy.
    /// It works the same with or without weapons, because it only looks at physics.
    /// </summary>
    private bool IsStompedBy(Collider2D player)
    {
        float verticalSpeed = player.attachedRigidbody.linearVelocity.y;
        bool isFalling = verticalSpeed < 0f;

        // The trigger is detected after the physics step, when the player may already be deep inside
        // the enemy (falling fast it moves ~0.5 units per step). So we check where the feet were
        // BEFORE that step: current position minus the distance travelled in one FixedUpdate.
        float feetBeforeStep = player.bounds.min.y - verticalSpeed * Time.fixedDeltaTime;
        bool wasAbove = feetBeforeStep > myCollider.bounds.center.y;

        return isFalling && wasAbove;
    }

    private void Die()
    {
        isDead = true;
        //TODO: Add sound and particle effects for enemy death
        Destroy(gameObject);
    }


    /// <summary>
    /// Flips the enemy's direction 
    /// </summary>
    private void TurnAround()
    {
        direction = -direction;
        transform.localScale = new Vector2(direction, 1f); // Flip the enemy's sprite
    }

    
}
