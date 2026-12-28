using UnityEngine;

// Plays the exit gate's opening animation once the player holds the artifact.
public class L5Gate : MonoBehaviour
{
    PlayerController player;

    void Start() { player = FindAnyObjectByType<PlayerController>(); }

    void Update()
    {
        if (player == null || !player.hasArtifact) return;
        GetComponent<Animator>().SetTrigger("Open");
        enabled = false;
    }
}
