using UnityEngine;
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

    [Header("Level Settings")]
    public string nextSceneName = "";

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private AudioSource audioSource;

    private float moveInput;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        coinCount = PlayerPrefs.GetInt("TotalCoins", 0);

        currentHearts = maxHearts;
        if (coinText != null) coinText.text = "Coins: " + coinCount;
        if (heartsText != null) heartsText.text = "Hearts: " + currentHearts;
    }

    void Update()
    {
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

        moveInput = Input.GetAxisRaw("Horizontal");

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
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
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

            if (audioSource != null && winSound != null)
                audioSource.PlayOneShot(winSound);

            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (collision.CompareTag("DeathZone"))
        {
            currentHearts = 0;
            if (heartsText != null) heartsText.text = "Hearts: 0";
            TriggerGameOver();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && invulnerableTimer <= 0)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        currentHearts--;
        invulnerableTimer = 1f;

        if (heartsText != null)
            heartsText.text = "Hearts: " + currentHearts;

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