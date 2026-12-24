using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float moveDistance = 3f; // المسافة التي يمشيها يميناً ويساراً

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
}