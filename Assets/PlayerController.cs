using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 13f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moveX = 1f;
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moveX = -1f;

        // هذا السطر ضروري لتحريك اللاعب فعلياً
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        // قلب اتجاه الشخصية يميناً ويساراً
        if (moveX > 0) sprite.flipX = false;
        else if (moveX < 0) sprite.flipX = true;

        // تفعيل أنيميشن المشي أو الوقوف
        anim.SetFloat("Speed", Mathf.Abs(moveX));

        // القفز عند الضغط على Space أو السهم العلوي
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // السماح بالقفز مجدداً عند لمس الأرض
        isGrounded = true;
    }
}