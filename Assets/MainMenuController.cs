using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Bashar-level1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}