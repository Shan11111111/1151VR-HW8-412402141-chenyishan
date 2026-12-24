using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;
    public float jumpForce = 13f;

    [Header("地面判定")]
    public LayerMask groundLayer;

    [Header("果實加速")]
    public float fruitSpeedBonus = 0.1f;
    public float fruitBoostDuration = 3f;
    public TMP_Text fruitText;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Animator animator;
    private PlayerHealth playerHealth;

    private float moveInput;
    private float originalScaleX;
    private float platformVelocity;

    private bool isGrounded;
    private bool isCleared;
    private bool jumpRequested;

    private bool mobileLeft;
    private bool mobileRight;

    private int fruitCount;
    private float boostUntil;

    public float PreviousFootY { get; private set; }

    private ContactPoint2D[] contacts =
        new ContactPoint2D[16];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();

        originalScaleX = Mathf.Abs(
            transform.localScale.x
        );

        PreviousFootY = playerCollider.bounds.min.y;
    }

    void Start()
    {
        UpdateFruitUI();
    }

    void Update()
    {
        if (isCleared) return;

        if (playerHealth != null &&
            playerHealth.IsDead)
            return;

        float keyboardInput = 0f;
        bool keyboardJump = false;

        // 電腦鍵盤控制

#if ENABLE_INPUT_SYSTEM

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed ||
                keyboard.aKey.isPressed)
            {
                keyboardInput -= 1f;
            }

            if (keyboard.rightArrowKey.isPressed ||
                keyboard.dKey.isPressed)
            {
                keyboardInput += 1f;
            }

            keyboardJump =
                keyboard.spaceKey.wasPressedThisFrame;
        }

#elif ENABLE_LEGACY_INPUT_MANAGER

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
        {
            keyboardInput -= 1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
        {
            keyboardInput += 1f;
        }

        keyboardJump =
            Input.GetKeyDown(KeyCode.Space);

#endif

        // 手機觸控移動

        float mobileInput = 0f;

        if (mobileLeft)
            mobileInput -= 1f;

        if (mobileRight)
            mobileInput += 1f;

        moveInput = Mathf.Clamp(
            keyboardInput + mobileInput,
            -1f,
            1f
        );

        if (keyboardJump)
        {
            jumpRequested = true;
        }

        // 兔兔原始圖片朝左
        // 根據移動方向翻轉圖片

        if (Mathf.Abs(moveInput) > 0.01f &&
            (playerHealth == null ||
             !playerHealth.IsKnockedBack))
        {
            Vector3 scale = transform.localScale;

            scale.x =
                -originalScaleX *
                Mathf.Sign(moveInput);

            transform.localScale = scale;
        }

        UpdateFruitUI();
    }

    void FixedUpdate()
    {
        // 記錄玩家腳底位置
        PreviousFootY = playerCollider.bounds.min.y;

        // 過關、死亡或受傷擊退期間
        // 暫停玩家移動控制

        if (isCleared ||
            (playerHealth != null &&
             (playerHealth.IsDead ||
              playerHealth.IsKnockedBack)))
        {
            jumpRequested = false;

            if (animator != null)
            {
                animator.SetBool(
                    "IsWalking",
                    false
                );
            }

            return;
        }

        // 判斷地面及移動雲朵
        CheckGround();

        // 果實加速
        float currentSpeed = moveSpeed;

        if (Time.time < boostUntil)
        {
            currentSpeed += fruitSpeedBonus;
        }

        // 玩家移動速度 + 雲朵移動速度
        // 即使沒有按方向鍵，也會跟著雲朵 이동

        float horizontalVelocity =
            moveInput * currentSpeed +
            platformVelocity;

        rb.linearVelocity = new Vector2(
            horizontalVelocity,
            rb.linearVelocity.y
        );

        // 物理跳躍

        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                0f
            );

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            // 跳躍音效
            AudioManager.Instance?.PlayJump();

            isGrounded = false;
        }

        jumpRequested = false;

        // 走路動畫

        if (animator != null)
        {
            animator.SetBool(
                "IsWalking",
                Mathf.Abs(moveInput) > 0.01f &&
                isGrounded
            );
        }
    }

    // =====================================
    // 地面及移動雲朵判定（修正版）
    // =====================================

    void CheckGround()
    {
        isGrounded = false;
        platformVelocity = 0f;

        int count =
            playerCollider.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            ContactPoint2D contact = contacts[i];

            // 忽略無效碰撞
            if (!contact.enabled)
                continue;

            // 忽略側面接觸
            if (Mathf.Abs(contact.normal.y) < 0.5f)
                continue;

            // 確認接觸點位於玩家腳底方向
            if (contact.point.y >=
                playerCollider.bounds.center.y)
            {
                continue;
            }

            // 找到真正被玩家踩住的物件

            Collider2D surface = contact.collider;

            if (surface == null ||
                surface == playerCollider ||
                surface.attachedRigidbody == rb)
            {
                surface = contact.otherCollider;
            }

            if (surface == null ||
                surface.attachedRigidbody == rb)
            {
                continue;
            }

            // 取得移動雲朵腳本

            MovingPlatform platform =
                surface.GetComponentInParent
                <MovingPlatform>();

            // 判斷是否屬於 Ground Layer

            bool isGroundLayer =
                (groundLayer.value &
                (1 << surface.gameObject.layer))
                != 0;

            // 不是地面或移動雲朵則忽略

            if (!isGroundLayer &&
                platform == null)
            {
                continue;
            }

            isGrounded = true;

            // 繼承移動雲朵的速度

            if (platform != null)
            {
                platformVelocity =
                    platform.HorizontalVelocity;

                break;
            }
        }
    }

    // =====================================
    // 果實收集與終點旗幟
    // =====================================

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isCleared) return;

        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            return;
        }

        // 收集果實

        if (other.CompareTag("Fruit"))
        {
            fruitCount++;

            // 每次收集重新計算三秒加速時間

            boostUntil =
                Time.time + fruitBoostDuration;

            // 收集果實音效
            AudioManager.Instance?.PlayCollect();

            other.gameObject.SetActive(false);

            Destroy(other.gameObject);

            UpdateFruitUI();
        }

        // 碰到終點旗幟

        else if (other.CompareTag("Flag"))
        {
            isCleared = true;

            rb.linearVelocity = Vector2.zero;

            Time.timeScale = 1f;

            SceneManager.LoadScene("ClearScene");
        }
    }

    // =====================================
    // 果實 UI 與加速倒數
    // =====================================

    void UpdateFruitUI()
    {
        if (fruitText == null) return;

        float remaining = Mathf.Max(
            0f,
            boostUntil - Time.time
        );

        if (remaining > 0f)
        {
            fruitText.text =
                "Fruit: " + fruitCount +
                "\nSpeed +" +
                fruitSpeedBonus.ToString("0.0") +
                " (" +
                remaining.ToString("0.0") +
                "s)";
        }
        else
        {
            fruitText.text =
                "Fruit: " + fruitCount;
        }
    }

    // =====================================
    // 踩踏小蟲後反彈
    // =====================================

    public void Bounce(float force)
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            0f
        );

        rb.AddForce(
            Vector2.up * force,
            ForceMode2D.Impulse
        );

        // 踩踏小蟲音效

        AudioManager.Instance?.PlayStomp();
    }

    // =====================================
    // Android 手機按鈕控制
    // =====================================

    public void SetMoveLeft(bool pressed)
    {
        mobileLeft = pressed;
    }

    public void SetMoveRight(bool pressed)
    {
        mobileRight = pressed;
    }

    public void RequestJump()
    {
        jumpRequested = true;
    }

    void OnDisable()
    {
        mobileLeft = false;
        mobileRight = false;

        moveInput = 0f;
        jumpRequested = false;

        if (animator != null)
        {
            animator.SetBool(
                "IsWalking",
                false
            );
        }
    }
}