using UnityEngine;

// Takes one heart when touched (spikes, fireballs). Cannot be stomped.
public class L5Hazard : MonoBehaviour
{
    static float nextHit;

    void OnTriggerStay2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player == null || Time.time < nextHit) return;
        nextHit = Time.time + 1f;
        player.SendMessage("TakeDamage"); // reuses the shared script without editing it
    }
}
