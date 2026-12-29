using TMPro;
using UnityEngine;

// Once touched, brings the player straight back here on death, a limited number of times.
// When the respawns run out the normal death screen stays up, and Retry restarts the level.
public class L5Checkpoint : MonoBehaviour
{
    public int respawns = 3;
    PlayerController player;
    TMP_Text counter;
    bool reached;

    void Start() { player = FindAnyObjectByType<PlayerController>(); }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || other.GetComponent<PlayerController>() == null) return;
        reached = true;
        GetComponent<SpriteRenderer>().color = Color.green;

        // copy the coin text so the counter matches the rest of the screen
        if (player.coinText == null) return;
        counter = Instantiate(player.coinText, player.coinText.transform.parent);
        counter.name = "RespawnText";
        counter.rectTransform.anchoredPosition += new Vector2(0f, -170f);
        ShowCount();
    }

    // runs after the shared script has handled the death, but before the frame is drawn
    void LateUpdate()
    {
        if (!reached || respawns <= 0 || player.currentHearts > 0) return;
        respawns--;
        ShowCount();

        if (player.gameOverUI != null && player.gameOverUI.gameOverPanel != null)
            player.gameOverUI.gameOverPanel.SetActive(false);

        var body = player.GetComponent<Rigidbody2D>();
        player.transform.position = transform.position;
        body.simulated = true;
        body.linearVelocity = Vector2.zero;
        player.enabled = true;
        player.currentHearts = player.maxHearts;
        player.SendMessage("UpdateHeartsUI");

        var cam = FindAnyObjectByType<CameraFollow>();
        if (cam != null)
            cam.transform.position = new Vector3(transform.position.x + cam.offset.x, transform.position.y + cam.offset.y, cam.offset.z);
    }

    void ShowCount()
    {
        if (counter != null) counter.text = "Respawns: " + respawns;
    }
}
