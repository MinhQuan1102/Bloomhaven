using UnityEngine;

public class UIMenuManager : Singleton<UIMenuManager>
{
    [SerializeField] private GameObject tabMainMenu, tabLevelSelection;

    public void OnClickPlay()
    {
        tabLevelSelection.SetActive(true);
        tabMainMenu.SetActive(false);
    }

    public void OnClickBack()
    {
        tabLevelSelection.SetActive(false);
        tabMainMenu.SetActive(true);
    }

    public void OnClickQuitGame()
    {
        Application.Quit();
    }
}