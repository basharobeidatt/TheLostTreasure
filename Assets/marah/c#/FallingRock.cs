using UnityEngine;

public class FallingRock : MonoBehaviour
{
    public float interval = 2f;     // معلق قبل ما يوقع
    public float breakTime = 0.3f;  // مدة التكسر
    public float hiddenTime = 1f;   // مختفي قبل ما يرجع

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Collider2D col2d;
    Vector3 startPos;
    bool falling;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        col2d = GetComponent<Collider2D>();
        startPos = transform.position;
        ResetRock();
    }

    void Fall()
    {
        falling = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!falling || col.GetContact(0).normal.y < 0.5f) return;

        falling = false;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col2d.enabled = false;
        anim.enabled = true;               // أنيميشن التكسر
        Invoke(nameof(Hide), breakTime);
    }

    void Hide()
    {
        sr.enabled = false;
        Invoke(nameof(ResetRock), hiddenTime);
    }

    void ResetRock()
    {
        transform.position = startPos;
        rb.bodyType = RigidbodyType2D.Kinematic;

        anim.enabled = true;
        anim.Rebind();
        anim.Update(0f);
        anim.enabled = false;

        sr.enabled = true;
        col2d.enabled = true;
        Invoke(nameof(Fall), interval);
    }
}