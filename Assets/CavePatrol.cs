using UnityEngine;

public class CavePatrol : MonoBehaviour
{
    public float distance = 3f;
    public float speed = 2f;

    private Vector3 startPos;
    private SpriteRenderer sprite;

    void Start()
    {
        startPos = transform.position;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float x = Mathf.PingPong(Time.time * speed, distance * 2) - distance;
        if (sprite != null) sprite.flipX = startPos.x + x < transform.position.x;
        transform.position = startPos + new Vector3(x, 0, 0);
    }
}