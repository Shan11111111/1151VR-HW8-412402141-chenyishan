
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class MovingPlatform : MonoBehaviour
{
    [Header("移動設定")]
    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private int direction = 1;

    public float HorizontalVelocity { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        float targetX = startPosition.x +
                        moveDistance * direction;

        float nextX = Mathf.MoveTowards(
            rb.position.x,
            targetX,
            moveSpeed * Time.fixedDeltaTime
        );

        HorizontalVelocity =
            (nextX - rb.position.x) / Time.fixedDeltaTime;

        rb.MovePosition(
            new Vector2(nextX, startPosition.y)
        );

        if (Mathf.Abs(nextX - targetX) < 0.001f)
        {
            direction *= -1;
        }
    }
}
