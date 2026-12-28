using UnityEngine;

// Opens the exit gate, picture by picture, once the player holds the artifact.
public class L5Gate : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 8f;
    PlayerController player;
    float time;

    void Start() { player = FindAnyObjectByType<PlayerController>(); }

    void Update()
    {
        if (player == null || !player.hasArtifact) return;
        time += Time.deltaTime;
        int frame = Mathf.Min((int)(time * framesPerSecond), frames.Length - 1);
        GetComponent<SpriteRenderer>().sprite = frames[frame];
    }
}
