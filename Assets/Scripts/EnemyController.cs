
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("巡邏設定")]
    public float moveSpeed = 1.5f;
    public float moveDistance = 2f;

    [Header("踩踏設定")]
    public float bounceForce = 7f;
    public float stompTolerance = 0.12f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D enemyCollider;

    private Vector2 startPosition;
    private int direction = 1;
    private bool defeated = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();

        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        if (defeated)
            return;

        float targetX =
            startPosition.x + direction * moveDistance;

        float nextX = Mathf.MoveTowards(
            rb.position.x,
            targetX,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(
            new Vector2(nextX, startPosition.y)
        );

        spriteRenderer.flipX = direction > 0;

        if (Mathf.Abs(nextX - targetX) < 0.001f)
        {
            direction *= -1;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (defeated || !other.CompareTag("Player"))
            return;

        PlayerController player =
            other.GetComponent<PlayerController>();

        PlayerHealth health =
            other.GetComponent<PlayerHealth>();

        Rigidbody2D playerRb =
            other.GetComponent<Rigidbody2D>();

        if (player == null ||
            health == null ||
            playerRb == null ||
            health.IsDead)
        {
            return;
        }

        bool isFalling =
            playerRb.linearVelocity.y < -0.1f;

        bool isAbove =
            player.PreviousFootY >=
            enemyCollider.bounds.max.y - stompTolerance;

        // 從上方踩踏小蟲
        if (isFalling && isAbove)
        {
            defeated = true;

            enemyCollider.enabled = false;
            spriteRenderer.enabled = false;

            player.Bounce(bounceForce);

            Destroy(gameObject);
        }
        else
        {
            // 側面碰撞，玩家扣血
            health.TakeDamage(
                1, enemyCollider.bounds.center
            );
        }
    }
}
