using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCardSelection : MonoBehaviour
{
    public static event Action OnShortRestClicked;
    public static event Action OnLongRestClicked;
    [SerializeField] private Transform availableCardsContainer;
    [SerializeField] private Transform discardedCardsContainer;
    [SerializeField] private Transform burnedCardsContainer;
    [SerializeField] private ActionButtonVisual buttonShortRest;
    [SerializeField] private ActionButtonVisual buttonLongRest;
    [SerializeField] private ActionCardPreselectVisual actionCardPreselectVisualPrefab;
    private BaseHeroCharacter hero;
    private List<ActionCardPreselectVisual> listActionCardPreselectVisual = new();

    private void Awake()
    {
        buttonShortRest.button.onClick.AddListener(() =>
        {
            OnShortRestClicked?.Invoke();
        });
        buttonLongRest.button.onClick.AddListener(() =>
        {
            OnLongRestClicked?.Invoke();
        });
    }

    public void SetHero(BaseHeroCharacter hero) => this.hero = hero;

    public void Reset()
    {
        // Clear
        ClearContainer(availableCardsContainer);
        ClearContainer(discardedCardsContainer);
        ClearContainer(burnedCardsContainer);

        // Spawn
        SpawnActionCards(
            hero.GetListOnGoingEffectCard(),
            availableCardsContainer,
            isOnGoingEffect: true);

        SpawnActionCards(
            hero.GetListAvailableActionCard(),
            availableCardsContainer);

        SpawnActionCards(
            hero.GetListDiscardActionCard(),
            discardedCardsContainer, 
            isDiscarded: true);

        SpawnActionCards(
            hero.GetListBurnedActionCard(),
            burnedCardsContainer,
            isBurned: true);

        buttonShortRest.button.interactable = hero.CanPerformRest();
        buttonLongRest.button.interactable = hero.CanPerformRest();
    }

    private void SpawnActionCards(
        HashSet<HeroActionCard> cards,
        Transform container,
        bool isDiscarded = false,
        bool isBurned = false,
        bool isOnGoingEffect = false
    )
    {
        List<HeroActionCard> sortedCards = cards
            .OrderBy(c => c.InitiativeValue)
            .ToList();
        // cards.ToList().Sort((a, b) => a.InitiativeValue - b.InitiativeValue);
        foreach (HeroActionCard card in sortedCards)
        {
            ActionCardPreselectVisual visual =
                Instantiate(actionCardPreselectVisualPrefab, container);

            visual.SetInfo(card, isDiscarded: isDiscarded, isBurned: isBurned, isOnGoingEffect: isOnGoingEffect);
            visual.OnSelected += CardSelectionManager.Instance.ActionCardPreselectVisual_OnSelect;

            listActionCardPreselectVisual.Add(visual);
        }
    }

    public void SetupAvailableCardsToBurn()
    {
        availableCardsContainer.GetComponent<VerticalLayoutGroup>().padding.left = 0;
        discardedCardsContainer.GetComponent<VerticalLayoutGroup>().padding.left = 15;
        foreach(Transform child in availableCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            actionCardPreselectVisual.UpdateVisualUnselect();
            actionCardPreselectVisual.SetCanSelect(true);
            actionCardPreselectVisual.SetActiveImageCardToBurn(true);
        }
        foreach(Transform child in discardedCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            actionCardPreselectVisual.UpdateVisualUnselect();
            actionCardPreselectVisual.SetCanSelect(false);
            actionCardPreselectVisual.SetActiveImageCardToBurn(false);
        }
    }

    public void SetupDiscardedCardsToBurn()
    {
        availableCardsContainer.GetComponent<VerticalLayoutGroup>().padding.left = 15;
        discardedCardsContainer.GetComponent<VerticalLayoutGroup>().padding.left = 0;
        foreach(Transform child in availableCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            actionCardPreselectVisual.UpdateVisualUnselect();
            actionCardPreselectVisual.SetCanSelect(false);
            actionCardPreselectVisual.SetActiveImageCardToBurn(false);
        }
        foreach(Transform child in discardedCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            actionCardPreselectVisual.UpdateVisualUnselect();
            actionCardPreselectVisual.SetCanSelect(true);
            actionCardPreselectVisual.SetActiveImageCardToBurn(true);
        }
    }

    public void UnselectAllCards()
    {
        foreach(Transform child in availableCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            if (actionCardPreselectVisual.IsOnGoingEffect) continue;
            actionCardPreselectVisual.SetIsSelected(false);
            actionCardPreselectVisual.UpdateVisualUnselect();
        }
        foreach(Transform child in discardedCardsContainer)
        {
            ActionCardPreselectVisual actionCardPreselectVisual = child.GetComponent<ActionCardPreselectVisual>();
            actionCardPreselectVisual.SetIsSelected(false);
            actionCardPreselectVisual.UpdateVisualUnselect();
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
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}