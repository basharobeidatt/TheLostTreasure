using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float moveDistance = 3f; // المسافة التي يمشيها يميناً ويساراً
    public float bounceForce = 8f;  // قوة ارتداد اللاعب للأعلى بعد القفز على الوحش

    private Vector2 startPos;
    private int direction = 1;
    private SpriteRenderer sprite;

    void Start()
    {
        startPos = transform.position;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x >= startPos.x + moveDistance)
        {
            direction = -1;
            if (sprite != null) sprite.flipX = true;
        }
        else if (transform.position.x <= startPos.x - moveDistance)
        {
            direction = 1;
            if (sprite != null) sprite.flipX = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // فحص ما إذا كان اللاعب قادماً من الأعلى (نط على رأس الوحش)
            if (collision.contacts[0].normal.y < -0.5f)
            {
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                }
                Destroy(gameObject);
            }
        }
    }
}