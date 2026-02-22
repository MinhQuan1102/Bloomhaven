using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsVisual : MonoBehaviour
{
    public void OnClickResume()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }

    public void OnClickRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void OnClickMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }
}