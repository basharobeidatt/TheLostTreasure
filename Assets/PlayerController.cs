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
    public Image[] heartIcons;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public AudioClip hurtSound;
    public AudioClip gameOverSound;
    public AudioClip stompSound;
    public GameOverUI gameOverUI;
    private float invulnerableTimer = 0f;

    [Header("Coins, Artifact & Audio")]
    public int coinCount = 0;
    public bool hasArtifact = false;
    public TMP_Text coinText;
    public AudioClip coinSound;
    public AudioClip jumpSound;
    public AudioClip winSound;
    public AudioClip gateOpenSound;

    [Header("Level Settings")]
    public string nextSceneName = "";
    public Animator exitGateAnimator;
    public LevelCompleteUI levelCompleteUI;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private AudioSource audioSource;

    private float moveInput;
    private float touchMoveInput = 0f;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool isWinning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (SceneManager.GetActiveScene().name == "Bashar-level1")
        {
            PlayerPrefs.SetInt("TotalCoins", 0);
        }

        coinCount = PlayerPrefs.GetInt("TotalCoins", 0);
        currentHearts = maxHearts;

        if (coinText != null) coinText.text = "Coins: " + coinCount;
        UpdateHeartsUI();
    }

    void Update()
    {
        if (isWinning) return;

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
        moveInput = (touchMoveInput != 0f) ? touchMoveInput : keyboardInput;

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
        if (isWinning) return;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // --- دوال أزرار اللمس للأندرويد ---
    public void TouchLeftDown() { touchMoveInput = -1f; }
    public void TouchLeftUp() { if (touchMoveInput < 0f) touchMoveInput = 0f; }

    public void TouchRightDown() { touchMoveInput = 1f; }
    public void TouchRightUp() { if (touchMoveInput > 0f) touchMoveInput = 0f; }

    public void TouchJump()
    {
        if (!isWinning)
            jumpBufferCounter = 0.12f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isWinning) return;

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

            if (exitGateAnimator != null)
                exitGateAnimator.SetTrigger("Open");

            if (audioSource != null && gateOpenSound != null)
                audioSource.PlayOneShot(gateOpenSound);

            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Exit"))
        {
            if (!hasArtifact) return;
            StartCoroutine(EnterGateAndWin(collision.transform));
        }
        else if (collision.CompareTag("DeathZone"))
        {
            currentHearts = 0;
            UpdateHeartsUI();
            TriggerGameOver();
        }
    }

    IEnumerator EnterGateAndWin(Transform gateTransform)
    {
        isWinning = true;
        touchMoveInput = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (anim != null)
            anim.SetFloat("Speed", 0f);

        Animator gateAnim = exitGateAnimator != null ? exitGateAnimator : gateTransform.GetComponent<Animator>();
        if (gateAnim != null)
            gateAnim.SetTrigger("Open");

        if (audioSource != null && winSound != null)
            audioSource.PlayOneShot(winSound);

        Vector3 startPos = transform.position;
        Vector3 targetPos = gateTransform.position;
        Vector3 startScale = transform.localScale;
        float enterDuration = 0.7f;
        float elapsed = 0f;

        while (elapsed < enterDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / enterDuration;

            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (sprite != null)
            {
                Color c = sprite.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                sprite.color = c;
            }

            yield return null;
        }

        float remainingWait = (winSound != null) ? Mathf.Max(0.2f, winSound.length - enterDuration) : 0.5f;
        yield return new WaitForSeconds(remainingWait);

        if (levelCompleteUI != null)
        {
            levelCompleteUI.ShowLevelComplete(nextSceneName);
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isWinning) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            bool stompedFromAbove = false;
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    stompedFromAbove = true;
                    break;
                }
            }

            if (stompedFromAbove)
            {
                Destroy(collision.gameObject);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10f);

                if (audioSource != null && (stompSound != null || coinSound != null))
                    audioSource.PlayOneShot(stompSound != null ? stompSound : coinSound);
            }
            else if (invulnerableTimer <= 0)
            {
                TakeDamage();
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isWinning) return;

        if (collision.gameObject.CompareTag("Enemy") && invulnerableTimer <= 0)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f) return;
            }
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

    void UpdateHeartsUI()
    {
        if (heartIcons == null) return;

        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] != null)
            {
                heartIcons[i].sprite = (i < currentHearts) ? fullHeart : emptyHeart;
            }
        }
    }

    void TriggerGameOver()
    {
        coinCount = 0;
        touchMoveInput = 0f;
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();
        if (coinText != null) coinText.text = "Coins: 0";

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
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}