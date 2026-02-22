using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CharacterDeckSelection : MonoBehaviour
{   
    [SerializeField] private ActionCardPreselectVisual actionCardPreselectVisualPrefab;
    [SerializeField] private Transform container;
    [SerializeField] private TextMeshProUGUI textNumberCardEquipped;
    private CanvasGroup canvasGroup;
    private BaseHeroCharacter hero;
    private List<ActionCardPreselectVisual> listCard = new();

    public void SetHero(BaseHeroCharacter hero) => this.hero = hero;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Reset()
    {
        // Clear
        // ClearContainer(container);

        List<HeroActionCard> sortedCards = hero.GetListActionCard()
            .OrderBy(c => c.InitiativeValue)
            .ToList();
        // cards.ToList().Sort((a, b) => a.InitiativeValue - b.InitiativeValue);
        foreach (HeroActionCard card in sortedCards)
        {
            ActionCardPreselectVisual visual =
                Instantiate(actionCardPreselectVisualPrefab, container);

            visual.SetInfo(card, false, false);
            listCard.Add(visual);
            visual.OnSelected += DeckSelectionManager.Instance.ActionCardPreselectVisual_OnSelect;
        }
    }

    public void GetPreviouslySelectedCards()
    {
        string cardIndexValues = PlayerPrefs.GetString(hero.GetCharacterSO().Key);
        List<int> listIndex = cardIndexValues
            .Split(',')
            .Select(int.Parse)
            .ToList();
        foreach(ActionCardPreselectVisual cardVisual in listCard)
        {
            if (listIndex.Contains(cardVisual.GetActionCard().Index))
            {
                DeckSelectionManager.Instance.RestorePreviousSelectedDeck(hero, cardVisual);
            }
        }
        UpdateTextNumberCardSelected(listIndex.Count, hero.GetCharacterSO().MaxAbilityCard);

    }

    public void UpdateTextNumberCardSelected(int numberSelected, int numberMax)
    {
        textNumberCardEquipped.text = $"{numberSelected}/{numberMax} Equipped";
    }

    public void DisableAllCardsWhenMaxReached(bool isMaxReached)
    {
        if (isMaxReached)
        {
            foreach(ActionCardPreselectVisual card in listCard)
            {
                if (!card.GetIsSelected())
                {
                    card.SetCanSelect(false);
                }
            }
        }
        else
        {
            foreach(ActionCardPreselectVisual card in listCard)
            {
                card.SetCanSelect(true);
            }
        }
    }

    private void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(container.GetChild(i).gameObject);
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

}