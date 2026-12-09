using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuToGame : MonoBehaviour
{
    public void PLaygame()
    {
        SceneManager.LoadScene("Noel och Robin");
    }

    public void Settings()
    {
        SceneManager.LoadScene("SettingsMenu");
    }

}