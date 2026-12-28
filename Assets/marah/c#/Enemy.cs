using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;    // قديش يبعد يمين وشمال
    public AudioClip dieSound;

    float startX;
    int direction = 1;
    bool dead;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime, Space.World);

        if (transform.position.x > startX + distance) direction = -1;
        if (transform.position.x < startX - distance) direction = 1;

        GetComponent<SpriteRenderer>().flipX = direction < 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player == null || dead) return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        bool stomped = rb.linearVelocity.y < 0.1f &&
                       other.bounds.min.y > GetComponent<Collider2D>().bounds.center.y;

        if (stomped)
        {
            dead = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 7f);   // نطة صغيرة
            if (dieSound != null)
                AudioSource.PlayClipAtPoint(dieSound, Camera.main.transform.position);
            Destroy(gameObject);
        }
        else
        {
            player.TakeDamage();
        }
    }
}