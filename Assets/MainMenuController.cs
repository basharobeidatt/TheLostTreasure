using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        PlayerPrefs.SetInt("TotalCoins", 0);
        SceneManager.LoadScene("Bashar-level1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
