using System.Collections.Generic;
using UnityEngine;

public class TabCharacterSelection : MonoBehaviour
{
    // [SerializeField] private CharacterCardSelectionMenu characterCardSelectionMenuPrefab;
    // [SerializeField] private Transform container;
    // private List<BaseHeroCharacter> listSelectedHero;
    // private Dictionary<BaseHeroCharacter, CharacterCardSelectionMenu> heroCardSelectionDict = new();
    // private Dictionary<BaseHeroCharacter, HashSet<HeroActionCard>> heroActionCardDict = new();

    // private void Awake()
    // {
    // }

    // public void InitCardSelectionVisual()
    // {
    //     ClearContainer(container);
    //     foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
    //     {
    //         Debug.Log("InitCardSelectionVisual FOR " + hero.GetName());
    //         CharacterCardSelectionMenu characterCardSelection = Instantiate(characterCardSelectionMenuPrefab, container);
    //         heroCardSelectionDict[hero] = characterCardSelection;
    //         // characterCardSelection.SetHero(hero);
    //         // characterCardSelection.Reset();

    //         // CharacterIconVisual characterIconVisual = Instantiate(characterIconVisualPrefab, characterTabContainer);
    //         // heroIconDict[hero] = characterIconVisual;
    //         // characterIconVisual.SetInfo(hero);
    //     }
    // }

    private void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }
}