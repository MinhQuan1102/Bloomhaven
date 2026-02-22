using UnityEngine;

public class LevelSelection : MonoBehaviour
{
    [SerializeField] private LevelSelectionVisual levelSelectPrefab;
    [SerializeField] private Transform levelSelectContainer;
    [SerializeField] private LevelDataSO[] listLevelData;

    private void Awake()
    {
        for (int i = 0; i < listLevelData.Length; i++)
        {
            LevelDataSO levelData = listLevelData[i];
            LevelSelectionVisual levelSelectionVisual = Instantiate(levelSelectPrefab, levelSelectContainer);
            levelSelectionVisual.SetLevelData(i + 1, levelData);

        }
    }
}
