using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 13f;

    [Header("Health (3 Hearts)")]
    public int maxHearts = 3;
    public int currentHearts;
    public TMP_Text heartsText;
    public AudioClip hurtSound;
    public AudioClip gameOverSound;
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
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        currentHearts = maxHearts;
        if (coinText != null) coinText.text = "Coins: " + coinCount;
        if (heartsText != null) heartsText.text = "Hearts: " + currentHearts;
    }

    void Update()
    {
        if (invulnerableTimer > 0)
            invulnerableTimer -= Time.deltaTime;

        float moveX = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moveX = 1f;
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moveX = -1f;

        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        if (moveX > 0) sprite.flipX = false;
        else if (moveX < 0) sprite.flipX = true;

        anim.SetFloat("Speed", Mathf.Abs(moveX));

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            coinCount++;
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
            if (!hasArtifact) return; // البوابة لا تفتح بدون الـ Artifact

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
            if (audioSource != null && gameOverSound != null)
                audioSource.PlayOneShot(gameOverSound);

            enabled = false;
            Invoke(nameof(RestartLevel), 0.8f);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && invulnerableTimer <= 0)
        {
            TakeDamage();
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    void TakeDamage()
    {
        currentHearts--;
        invulnerableTimer = 1f;

        if (heartsText != null)
            heartsText.text = "Hearts: " + currentHearts;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8f);

        if (currentHearts <= 0)
        {
            if (audioSource != null && gameOverSound != null)
                audioSource.PlayOneShot(gameOverSound);

            enabled = false;
            Invoke(nameof(RestartLevel), 0.8f);
        }
        else
        {
            if (audioSource != null && hurtSound != null)
                audioSource.PlayOneShot(hurtSound);
        }
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}