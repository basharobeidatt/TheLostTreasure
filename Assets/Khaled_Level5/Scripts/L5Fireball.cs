using UnityEngine;

// Leaps out of the lava, falls back, waits, repeats.
public class L5Fireball : MonoBehaviour
{
    public float height = 6f;
    public float period = 3f;
    public float delay = 0f;
    Vector3 start;

    void Start() { start = transform.position; }

    void Update()
    {
        float wave = Mathf.Sin((Time.timeSinceLevelLoad + delay) * Mathf.PI * 2f / period);
        transform.position = start + Vector3.up * Mathf.Max(0f, wave) * height;
    }
}
