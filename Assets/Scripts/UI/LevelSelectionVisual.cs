using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LevelSelectionVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private Button button;
    private LevelDataSO levelDataSO;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    public void SetLevelData(int level, LevelDataSO levelData)
    {
        text.text = level.ToString();
        levelDataSO = levelData;   
        button.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("SceneLevel " + level); 
        });
    }
}