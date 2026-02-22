using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelResultVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;
    [SerializeField] private ButtonVisual buttonNextLevel;

    public void Setup(bool isVictory)
    {
        textResult.text = isVictory ? "Victory" : "Defeat";
        buttonNextLevel.gameObject.SetActive(isVictory);
    }

    public void OnClickNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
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