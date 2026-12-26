using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void ShowGameOver()
    {
        // تصفير عداد الكوينز عند الخسارة
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RetryLevel()
    {
        // تصفير عداد الكوينز وإعادة الوقت قبل إعادة تحميل المرحلة
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}