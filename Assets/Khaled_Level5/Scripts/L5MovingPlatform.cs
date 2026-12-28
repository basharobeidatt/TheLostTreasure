using UnityEngine;

// Moves left and right and carries the player.
public class L5MovingPlatform : MonoBehaviour
{
    public float distance = 2f;
    public float speed = 2f;
    Rigidbody2D rb;
    Vector2 start, delta;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        start = rb.position;
    }

    void FixedUpdate()
    {
        float x = Mathf.PingPong(Time.timeSinceLevelLoad * speed + distance, distance * 2f) - distance;
        Vector2 next = start + Vector2.right * x;
        delta = next - rb.position;
        rb.MovePosition(next);
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.gameObject.GetComponent<PlayerController>() != null && c.transform.position.y > transform.position.y + 0.8f)
            c.rigidbody.position += delta;
    }
}
