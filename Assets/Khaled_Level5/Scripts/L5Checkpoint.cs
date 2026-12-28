using UnityEngine;
using UnityEngine.SceneManagement;

// Remembers the respawn point across Retry. Cleared when another scene loads.
public class L5Checkpoint : MonoBehaviour
{
    static bool saved;
    static Vector3 point;
    static string level;

    [RuntimeInitializeOnLoadMethod]
    static void Hook()
    {
        saved = false;
        SceneManager.sceneLoaded += (scene, mode) => { if (scene.name != level) saved = false; };
    }

    void Start()
    {
        level = gameObject.scene.name;
        var player = FindAnyObjectByType<PlayerController>();
        if (saved && player != null) player.transform.position = point;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        saved = true;
        point = transform.position;
        GetComponent<SpriteRenderer>().color = Color.green;
    }
}
