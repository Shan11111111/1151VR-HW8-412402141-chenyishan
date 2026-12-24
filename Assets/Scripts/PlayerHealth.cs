using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("生命值")]
    public int maxHealth = 3;

    [Header("受傷設定")]
    public float flashDuration = 0.2f;
    public float knockbackDuration = 0.2f;
    public float invincibleDuration = 0.8f;

    public float knockbackX = 5f;
    public float knockbackY = 4f;

    [Header("掉落判定")]
    public float fallY = -2f;

    [Header("UI")]
    public TMP_Text healthText;
    public GameFlowUI gameFlowUI;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private int currentHealth;

    private float invincibleUntil;
    private float knockbackUntil;

    public bool IsDead { get; private set; }

    public bool IsKnockedBack
    {
        get
        {
            return Time.time < knockbackUntil;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        spriteRenderer =
            GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        if (IsDead) return;

        // 掉入地面缺口
        if (transform.position.y < fallY)
        {
            IsDead = true;

            // 掉落音效
            AudioManager.Instance?.PlayFall();

            RestartGame(
                "兔兔掉下去了！\n" +
                "即將返回牢籠入口，" +
                "請小心地面缺口。"
            );
        }
    }

    public void TakeDamage(
        int damage,
        Vector2 enemyPosition
    )
    {
        if (IsDead) return;

        // 無敵期間不會重複扣血
        if (Time.time < invincibleUntil)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        UpdateHealthUI();

        // 受傷音效
        AudioManager.Instance?.PlayHurt();

        invincibleUntil =
            Time.time + invincibleDuration;

        knockbackUntil =
            Time.time + knockbackDuration;

        // 顯示受傷提示
        if (gameFlowUI != null)
        {
            gameFlowUI.ShowNotice(
                "被小蟲碰到了！生命值 -" +
                damage + "\n" +
                "從上方踩踏小蟲的頭部，" +
                "就能消滅牠。"
            );
        }

        // 反方向擊退
        float direction =
            transform.position.x >= enemyPosition.x
            ? 1f : -1f;

        rb.linearVelocity = new Vector2(
            direction * knockbackX,
            knockbackY
        );

        // 判斷是否死亡
        if (currentHealth <= 0)
        {
            IsDead = true;
        }

        StartCoroutine(DamageEffect());
    }

    IEnumerator DamageEffect()
    {
        float elapsed = 0f;

        // 受傷閃爍
        while (elapsed < flashDuration)
        {
            spriteRenderer.enabled =
                !spriteRenderer.enabled;

            yield return new WaitForSeconds(0.05f);

            elapsed += 0.05f;
        }

        spriteRenderer.enabled = true;

        // 生命值歸零
        if (currentHealth <= 0)
        {
            // 死亡音效
            AudioManager.Instance?.PlayDeath();

            RestartGame(
                "生命值已歸零！\n" +
                "生命值將恢復為 " +
                maxHealth +
                " 點，請重新逃離洞穴。"
            );
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text =
                "生命值：" +
                currentHealth +
                " / " +
                maxHealth;
        }
    }

    void RestartGame(string message)
    {
        if (gameFlowUI != null)
        {
            gameFlowUI.ShowFailure(message);
        }
        else
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
    }
}