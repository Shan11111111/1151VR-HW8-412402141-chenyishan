
using System.Collections;
using UnityEngine;

public class TemporaryPlatform : MonoBehaviour
{
    [Header("平台消失設定")]
    public float disappearDelay = 0.8f;
    public float respawnDelay = 3f;

    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;

    private Color originalColor;
    private bool isActivated = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();

        originalColor = spriteRenderer.color;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayer(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckPlayer(collision);
    }

    void CheckPlayer(Collision2D collision)
    {
        if (isActivated)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // 確認兔兔位於平台上方
            if (collision.collider.bounds.center.y >
                platformCollider.bounds.max.y)
            {
                StartCoroutine(DisappearPlatform());
            }
        }
    }

    IEnumerator DisappearPlatform()
    {
        isActivated = true;

        float elapsed = 0f;

        // 平台逐漸透明
        while (elapsed < disappearDelay)
        {
            elapsed += Time.deltaTime;

            Color color = originalColor;

            color.a = Mathf.Lerp(
                originalColor.a,
                0f,
                elapsed / disappearDelay
            );

            spriteRenderer.color = color;

            yield return null;
        }

        // 關閉平台顯示及碰撞
        spriteRenderer.enabled = false;
        platformCollider.enabled = false;

        // 等待平台恢復
        yield return new WaitForSeconds(respawnDelay);

        // 重新顯示平台與碰撞器
        spriteRenderer.color = originalColor;
        spriteRenderer.enabled = true;
        platformCollider.enabled = true;

        isActivated = false;
    }
}
