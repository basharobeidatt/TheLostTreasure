using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text heartsText;
    int health = 3;
    float nextHitTime;

    void Start()
    {
        heartsText.text = "Hearts: " + health;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trap")) TakeDamage();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap")) TakeDamage();
    }

   public void TakeDamage()
    {
        if (health <= 0 || Time.time < nextHitTime) return;
        nextHitTime = Time.time + 1f;
        health--;
        heartsText.text = "Hearts: " + health;

        if (health == 0)
            Invoke("Reload", 2f);   // استنى ثانيتين
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}