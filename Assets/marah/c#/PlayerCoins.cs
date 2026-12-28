using UnityEngine;
using TMPro;

public class PlayerCoins : MonoBehaviour
{
    public TMP_Text coinText;
    private int coins = 0;

    void Start()
    {
       coinText.text = "coins: 0";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            other.enabled = false; // عشان ما تنحسب مرتين
            coins=+1;
            coinText.text = "coins: " + coins;
            Destroy(other.gameObject);
        }
    }
}