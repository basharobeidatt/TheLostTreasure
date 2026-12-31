using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Smooth Jump")]
    public float moveSpeed = 6f;
    public float jumpForce = 14f;
    public float fallMultiplier = 2.5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Health (3 Hearts) & Game Over")]
    public int maxHearts = 3;
    public int currentHearts;
    public Image[] heartImages;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;
    public TMP_Text heartsText;
    public AudioClip hurtSound;
    public AudioClip gameOverSound;
    public GameOverUI gameOverUI;
    private float invulnerableTimer = 0f;

    [Header("Coins, Artifact & Audio")]
    public int coinCount = 0;
    public bool hasArtifact = false;
    public TMP_Text coinText;
    public AudioClip coinSound;
    public AudioClip jumpSound;
    public AudioClip winSound;

    [Header("Mobile Controls")]
    public GameObject mobileControlsPanel;
    private float mobileMoveInput = 0f;

    [Header("Level Settings & End Menu")]
    public GameObject levelCompletePanel;
    public string nextSceneName = "";

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private AudioSource audioSource;

    private float moveInput;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool isLevelCompleted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (mobileControlsPanel != null)
        {
#if UNITY_EDITOR
            bool isSimulator = UnityEngine.Device.Application.isMobilePlatform;
            mobileControlsPanel.SetActive(isSimulator);
#else
            bool isMobileWeb = UnityEngine.Device.Application.isMobilePlatform 
                               || Application.isMobilePlatform 
                               || Input.touchSupported 
                               || SystemInfo.deviceType == DeviceType.Handheld;
            mobileControlsPanel.SetActive(isMobileWeb);
#endif
        }

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        coinCount = 0;
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();

        currentHearts = maxHearts;
        UpdateHeartsUI();
        if (coinText != null) coinText.text = "Coins: " + coinCount;
    }

    void UpdateHeartsUI()
    {
        if (heartsText != null)
            heartsText.text = "Hearts: " + currentHearts;

        if (heartImages != null)
        {
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (heartImages[i] == null) continue;

                if (fullHeartSprite != null && emptyHeartSprite != null)
                {
                    heartImages[i].enabled = true;
                    heartImages[i].sprite = (i < currentHearts) ? fullHeartSprite : emptyHeartSprite;
                }
                else
                {
                    heartImages[i].enabled = (i < currentHearts);
                }
            }
        }
    }

    void Update()
    {
        if (isLevelCompleted) return;

        if (invulnerableTimer > 0)
        {
            invulnerableTimer -= Time.deltaTime;
            if (sprite != null)
                sprite.color = (Mathf.FloorToInt(invulnerableTimer * 15) % 2 == 0) ? new Color(1f, 0.4f, 0.4f, 0.7f) : Color.white;
        }
        else if (sprite != null && sprite.color != Color.white)
        {
            sprite.color = Color.white;
        }

        float keyboardInput = Input.GetAxisRaw("Horizontal");
        moveInput = (keyboardInput != 0) ? keyboardInput : mobileMoveInput;

        if (moveInput > 0) sprite.flipX = false;
        else if (moveInput < 0) sprite.flipX = true;

        if (anim != null)
            anim.SetFloat("Speed", Mathf.Abs(moveInput));

        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
            coyoteTimeCounter = 0.12f;
        else
            coyoteTimeCounter -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            jumpBufferCounter = 0.12f;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (isLevelCompleted)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void TouchLeft() { mobileMoveInput = -1f; }
    public void TouchRight() { mobileMoveInput = 1f; }
    public void TouchStop() { mobileMoveInput = 0f; }
    public void TouchJump() { jumpBufferCounter = 0.12f; }

    public void MoveLeftDown() { mobileMoveInput = -1f; }
    public void MoveRightDown() { mobileMoveInput = 1f; }
    public void StopMove() { mobileMoveInput = 0f; }
    public void JumpButtonDown() { jumpBufferCounter = 0.12f; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isLevelCompleted) return;

        if (collision.CompareTag("Coin"))
        {
            coinCount++;
            PlayerPrefs.SetInt("TotalCoins", coinCount);
            if (coinText != null)
                coinText.text = "Coins: " + coinCount;

            if (audioSource != null && coinSound != null)
                audioSource.PlayOneShot(coinSound);

            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Artifact"))
        {
            hasArtifact = true;
            if (audioSource != null && coinSound != null)
                audioSource.PlayOneShot(coinSound);

            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Exit"))
        {
            if (!hasArtifact) return;

            StartCoroutine(HandleExitWin());
        }
        else if (collision.CompareTag("DeathZone"))
        {
            currentHearts = 0;
            UpdateHeartsUI();
            TriggerGameOver();
        }
    }

    IEnumerator HandleExitWin()
    {
        isLevelCompleted = true;
        moveInput = 0f;
        mobileMoveInput = 0f;
        rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.SetFloat("Speed", 0f);

        if (audioSource != null && winSound != null)
            audioSource.PlayOneShot(winSound);

        yield return new WaitForSeconds(0.5f);

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
        else if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isLevelCompleted) return;

        if (collision.gameObject.CompareTag("Enemy") && invulnerableTimer <= 0)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        currentHearts--;
        invulnerableTimer = 1f;
        UpdateHeartsUI();

        if (currentHearts <= 0)
        {
            TriggerGameOver();
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8f);
            if (audioSource != null && hurtSound != null)
                audioSource.PlayOneShot(hurtSound);
        }
    }

    void TriggerGameOver()
    {
        if (sprite != null) sprite.color = Color.white;
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        enabled = false;

        if (gameOverUI != null)
            gameOverUI.ShowGameOver();
        else
            Invoke(nameof(RestartLevel), 0.8f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}