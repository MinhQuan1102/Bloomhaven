using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeckSelectionManager : Singleton<DeckSelectionManager>
{
    public event Action OnClickStart;
    [SerializeField] private CharacterDeckSelection characterDeckSelectionPrefab;
    [SerializeField] private CharacterDeckIconVisual characterDeckIconVisualPrefab;
    [SerializeField] private Transform characterDeckSelectionContainer;
    [SerializeField] private Transform characterTabContainer;
    [SerializeField] private BaseHeroCharacter selectedHero;
    private readonly Dictionary<BaseHeroCharacter, CharacterDeckIconVisual> heroIconDict = new();
    private readonly Dictionary<BaseHeroCharacter, CharacterDeckSelection> heroCardSelectionDict = new();
    private readonly Dictionary<BaseHeroCharacter, HashSet<HeroActionCard>> heroActionCardDict = new();
    
    private void Start()
    {
        GameStateManager.Instance.SetGameState(EGameState.DeckSelection);
        InitDeckSelectionVisual();
        Reset();
    }

    private void InitDeckSelectionVisual()
    {
        ClearContainer(characterDeckSelectionContainer);
        // ClearContainer(characterTabContainer);
        foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
        {
            CharacterDeckSelection characterCardSelection = Instantiate(characterDeckSelectionPrefab, characterDeckSelectionContainer);
            heroCardSelectionDict[hero] = characterCardSelection;
            characterCardSelection.SetHero(hero);

            CharacterDeckIconVisual characterIconVisual = Instantiate(characterDeckIconVisualPrefab, characterTabContainer);
            heroIconDict[hero] = characterIconVisual;
            characterIconVisual.SetInfo(hero);

            heroActionCardDict[hero] = new();
        }
        SetSelectedHero(CharacterManager.Instance.GetListHero()[0]);
    
    }

    public void SetSelectedHero(BaseHeroCharacter character)
    {
        selectedHero = character;
        ChangeTab();
    }

    private void ChangeTab()
    {
        // if (GameStateManager.Instance.GetGameState() != EGameState.CardSelection
        //     && GameStateManager.Instance.GetGameState() != EGameState.PerformLongRest
        //     && GameStateManager.Instance.GetGameState() != EGameState.DealDamage
        // ) return;
        foreach(KeyValuePair<BaseHeroCharacter, CharacterDeckIconVisual> kvp in heroIconDict)
        {
            if (kvp.Key == selectedHero)
            {
                kvp.Value.SetSelected(true);
            }
            else
            {
                kvp.Value.SetSelected(false);
            }
        }
        foreach(KeyValuePair<BaseHeroCharacter, CharacterDeckSelection> kvp in heroCardSelectionDict)
        {
            if (kvp.Key == selectedHero)
            {
                kvp.Value.Show();
            }
            else
            {
                kvp.Value.Hide();
            }
        }
        if (heroActionCardDict.TryGetValue(selectedHero, out HashSet<HeroActionCard> listSelectedCard))
        {
            heroCardSelectionDict[selectedHero].UpdateTextNumberCardSelected(listSelectedCard.Count, selectedHero.GetCharacterSO().MaxAbilityCard);
        }
    }

    public void ActionCardPreselectVisual_OnSelect(object sender, HeroActionCard card)
    {
        if (sender is ActionCardPreselectVisual actionCardPreselectVisual
            && heroActionCardDict.TryGetValue(selectedHero, out HashSet<HeroActionCard> listSelectedCard)
        )
        {
            if (listSelectedCard.Contains(card))
            {
                actionCardPreselectVisual.UpdateVisualUnselect();
                actionCardPreselectVisual.SetIsSelected(false);
                listSelectedCard.Remove(card);
            }
            else if (listSelectedCard.Count < selectedHero.GetCharacterSO().MaxAbilityCard)
            {
                actionCardPreselectVisual.UpdateVisualSelect();
                listSelectedCard.Add(card);
            }
            heroCardSelectionDict[selectedHero].DisableAllCardsWhenMaxReached(listSelectedCard.Count >= selectedHero.GetCharacterSO().MaxAbilityCard);
            heroCardSelectionDict[selectedHero].UpdateTextNumberCardSelected(listSelectedCard.Count, selectedHero.GetCharacterSO().MaxAbilityCard);

            CheckCanEndSelection();
        }
    }

    public void RestorePreviousSelectedDeck(BaseHeroCharacter hero, ActionCardPreselectVisual cardPreselectVisual)
    {
        if (heroActionCardDict.TryGetValue(hero, out HashSet<HeroActionCard> listSelectedCard))
        {
            listSelectedCard.Add(cardPreselectVisual.GetActionCard());
            cardPreselectVisual.SetIsSelected(true);
            cardPreselectVisual.UpdateVisualSelect();
        }  
    }

    private void CheckCanEndSelection()
    {
        bool isEnable =
            heroActionCardDict.Count > 0 &&
            heroActionCardDict.All(kvp =>
            {
                BaseCharacter hero = kvp.Key;
                var cards = kvp.Value;
                int maxAbilityCard = hero.GetCharacterSO().MaxAbilityCard;
                return cards.Count == maxAbilityCard;
            });

        UIInGameManager.Instance.SetEnableActionButton(
            EActionButtonType.StartGame,
            isEnable);
    }

    public void OnClickStartGame()
    {
        foreach (BaseHeroCharacter hero in heroActionCardDict.Keys.ToList())
        {
            HashSet<HeroActionCard> heroActionCards = heroActionCardDict[hero];

            var indexList = heroActionCards.Select(card => card.Index);
            string cardIndexValues = string.Join(",", indexList);
            string cardKey = hero.GetCharacterSO().Key;
            PlayerPrefs.SetString(cardKey, cardIndexValues);

            foreach(HeroActionCard card in heroActionCards)
            {
                hero.AddAvailableCard(card);
            }
        }
        TurnManager.Instance.NextTurn();
        GameStateManager.Instance.SetGameState(EGameState.CardSelection);
        CardSelectionManager.Instance.InitCardSelectionVisual();
        OnClickStart?.Invoke();
    }

    public void Reset()
    {
        foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
        {
            heroActionCardDict[hero] = new();
            heroCardSelectionDict[hero].Reset();
            heroCardSelectionDict[hero].GetPreviouslySelectedCards();
        }
        CheckCanEndSelection();
    }

    private void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }
}