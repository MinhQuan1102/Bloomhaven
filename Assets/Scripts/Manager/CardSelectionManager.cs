using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardSelectionManager : Singleton<CardSelectionManager>
{
    public event EventHandler<BaseHeroCharacter> OnSelectedHeroForActionCardChanged;
    public event EventHandler<OnCardSelectedEventArgs> OnEnemyCardSelected;
    public class OnCardSelectedEventArgs : EventArgs
    {
        public BaseEnemyCharacter enemy;
        public EnemyActionCard enemyActionCard;
        public int initiativeValue;
    }

    public event Action<BaseCharacter, int> OnInitiativeValueChanged;
    public event Action OnConfirmSelection;
    [SerializeField] private CharacterCardSelection characterCardSelectionPrefab;
    [SerializeField] private CharacterIconVisual characterIconVisualPrefab;
    [SerializeField] private ActionCardPreselectVisual actionCardPreselectVisualPrefab;
    [SerializeField] private Transform characterCardSelectionContainer;
    [SerializeField] private Transform characterTabContainer;
    [SerializeField] private BaseHeroCharacter selectedHero;
    [SerializeField] private LayerMask layerCharacter;
    [SerializeField] private LayerMask layerMouseWorld;
    private Dictionary<BaseHeroCharacter, CharacterIconVisual> heroIconDict = new();
    private Dictionary<BaseHeroCharacter, CharacterCardSelection> heroCardSelectionDict = new();
    private Dictionary<BaseHeroCharacter, HashSet<HeroActionCard>> heroActionCardDict = new();
    private Dictionary<BaseHeroCharacter, int> heroInitiativeDict = new();
    private List<ActionCardPreselectVisual> listActionCardPreselectVisual = new();
    private List<HeroActionCard> listSelectedCardToBurn = new();

    private void Start()
    {
        InitCardSelectionVisual();
        Reset();
        CharacterHeaderVisual.OnClicked += CharacterHeaderVisual_OnClicked;
        BaseCharacter.OnAnyCharacterDead += BaseCharacter_OnAnyCharacterDead;
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged;
    }

    private void Update()
    {
        
        TryHandleUnitSelection();
        SetCharacterStartingPosition();
    }

    private void TryHandleUnitSelection()
    {
        if (InputManager.Instance.IsMouseButtonDown())
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            if (!LevelGrid.Instance.IsValidGridPosition(mouseGridPosition)) return;
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
            if (Physics.Raycast(ray, out RaycastHit hitInfo, float.MaxValue, layerCharacter))
            {
                if (hitInfo.transform.TryGetComponent(out BaseHeroCharacter hero))
                {
                    if (hero == selectedHero) return;
                    SetSelectedHero(hero);
                }
            }
            else if (Physics.Raycast(ray, out RaycastHit hitInfoo, float.MaxValue, layerMouseWorld))
            {
                if (!LevelGrid.Instance.IsValidGridPosition(mouseGridPosition)) return;
                BaseCharacter character = LevelGrid.Instance.GetCharacterAtGridPosition(mouseGridPosition);
                if (character == selectedHero) return;
                if (character is BaseHeroCharacter hero)
                {
                    selectedHero = hero;
                    SetSelectedHero(hero);
                    return;
                }
            }
        }
    }

    private void SetCharacterStartingPosition()
    {
        if (InputManager.Instance.IsMouseButtonDown())
        {   
            if (EventSystem.current.IsPointerOverGameObject())
                return;
            if (GameStateManager.Instance.GetGameState() == EGameState.CardSelection 
                && TurnManager.Instance.GetRound() == 1
            )
            {
                GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
                if (!LevelGrid.Instance.IsValidGridPosition(mouseGridPosition)
                    || !LevelGrid.Instance.IsStartingPosition(mouseGridPosition)
                    || LevelGrid.Instance.HasAnyCharacterOnGridPosition(mouseGridPosition)
                )
                {
                    return;
                }    
                selectedHero.transform.position = LevelGrid.Instance.GetWorldPosition(mouseGridPosition);
            }
        }
    }

    private void CharacterHeaderVisual_OnClicked(BaseHeroCharacter hero)
    {
        SetSelectedHero(hero);
    }

    private void BaseCharacter_OnAnyCharacterDead(object sender, EventArgs e)
    {
        if (sender is BaseHeroCharacter hero)
        {
            // listActionCardPreselectVisual.Remove(characterDict[baseCharacter]);
            heroIconDict.Remove(hero);
            heroCardSelectionDict.Remove(hero);
            heroActionCardDict.Remove(hero);
            heroInitiativeDict.Remove(hero);
            InitCardSelectionVisual();
        }
    }

    private void TurnManager_OnRoundChanged(object sender, int e)
    {
        SetSelectedHero(heroCardSelectionDict.ElementAt(0).Key);
        
    }

    private void ChangeTab()
    {
        // if (GameStateManager.Instance.GetGameState() != EGameState.CardSelection
        //     && GameStateManager.Instance.GetGameState() != EGameState.PerformLongRest
        //     && GameStateManager.Instance.GetGameState() != EGameState.DealDamage
        // ) return;
        foreach(KeyValuePair<BaseHeroCharacter, CharacterIconVisual> kvp in heroIconDict)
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
        foreach(KeyValuePair<BaseHeroCharacter, CharacterCardSelection> kvp in heroCardSelectionDict)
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
    }


    public void InitCardSelectionVisual()
    {
        ClearContainer(characterCardSelectionContainer);
        ClearContainer(characterTabContainer);
        if (CharacterManager.Instance.GetListHero().Count > 0)
        {
            foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
            {
                CharacterCardSelection characterCardSelection = Instantiate(characterCardSelectionPrefab, characterCardSelectionContainer);
                heroCardSelectionDict[hero] = characterCardSelection;
                characterCardSelection.SetHero(hero);
                characterCardSelection.Reset();

                CharacterIconVisual characterIconVisual = Instantiate(characterIconVisualPrefab, characterTabContainer);
                heroIconDict[hero] = characterIconVisual;
                characterIconVisual.SetInfo(hero);
            }
            if (GameStateManager.Instance.GetGameState() == EGameState.CardSelection)
            {
                SetSelectedHero(CharacterManager.Instance.GetListHero()[0]);  
            }
        }
    }


    public void ActionCardPreselectVisual_OnSelect(object sender, HeroActionCard card)
    {
        switch (GameStateManager.Instance.GetGameState())
        {
            case EGameState.CardSelection:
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
                            // ⬇ Xử lý initiativeValue sau khi remove
                        }
                        else if (listSelectedCard.Count < 2)
                        {
                            actionCardPreselectVisual.UpdateVisualSelect();
                            listSelectedCard.Add(card);
                        }
                        UpdateInitiativeValue(listSelectedCard);
                        CheckCanEndSelection();
                    }
                    
                }
                break;
            case EGameState.Burn1AvaiableCard:
                {
                    if (!listSelectedCardToBurn.Contains(card))
                    {
                        listSelectedCardToBurn.Add(card);
                    }
                    UIInGameManager.Instance.SetActiveBurnCardContainer(true);
                    UIInGameManager.Instance.SetInfoBurnCardTakeDamage(listSelectedCardToBurn);
                }
                break;
            case EGameState.Burn2DiscardedCards:
                {
                    if (sender is ActionCardPreselectVisual actionCardPreselectVisual)
                    {
                        if (listSelectedCardToBurn.Contains(card))
                        {
                            actionCardPreselectVisual.UpdateVisualUnselect();
                            actionCardPreselectVisual.SetIsSelected(false);
                            listSelectedCardToBurn.Remove(card);
                        }
                        else if (listSelectedCardToBurn.Count < 2)
                        {
                            actionCardPreselectVisual.UpdateVisualSelect();
                            listSelectedCardToBurn.Add(card);
                            if (listSelectedCardToBurn.Count == 2)
                            {
                                UIInGameManager.Instance.SetActiveBurnCardContainer(true);
                                UIInGameManager.Instance.SetInfoBurnCardTakeDamage(listSelectedCardToBurn);
                            }
                        }  
                    }
                }
                break;
            case EGameState.PerformLongRest:
                if (!listSelectedCardToBurn.Contains(card))
                {
                    listSelectedCardToBurn.Add(card);
                }
                UIInGameManager.Instance.SetInfoBurnCardRest(card);
                break;
        }
    }

    public void UpdateLongRestInitiativeValue()
    {
        heroActionCardDict[selectedHero] = new();
        heroInitiativeDict[selectedHero] = 99;
        OnInitiativeValueChanged?.Invoke(selectedHero, 99);
        UnselectAllCards(selectedHero);
        CheckCanEndSelection();
    }

    private void UpdateInitiativeValue(HashSet<HeroActionCard> listSelectedCard)
    {
        if (listSelectedCard.Count == 1)
        {
            heroInitiativeDict[selectedHero] = listSelectedCard.ElementAt(0).InitiativeValue;
            OnInitiativeValueChanged?.Invoke(selectedHero, listSelectedCard.ElementAt(0).InitiativeValue);
        }
        else if (listSelectedCard.Count == 0)
        {
            heroInitiativeDict[selectedHero] = 100;
            OnInitiativeValueChanged?.Invoke(selectedHero, 100);
        }
    }

    private void CheckCanEndSelection()
    {

        // Tất cả hero phải chọn đủ 2 cards hoặc Long Rest (Initiative == 99)
        bool isEnable =
            heroActionCardDict.Count > 0 &&
            heroActionCardDict.All(kvp =>
            {
                var hero = kvp.Key;
                var cards = kvp.Value;

                return cards.Count == 2 ||
                    (cards.Count == 0 &&
                        heroInitiativeDict.TryGetValue(hero, out int initiative) &&
                        initiative == 99);
            });

        UIInGameManager.Instance.SetEnableActionButton(
            EActionButtonType.EndSelection,
            isEnable);
    }

    public void SetupAvailableCardsToBurn()
    {
        listSelectedCardToBurn.Clear();
        SetSelectedHero(CharacterActionManager.Instance.GetTargetCharacter());
        heroCardSelectionDict[selectedHero].SetupAvailableCardsToBurn();
    }

    public void SetupDiscardedCardsToBurn()
    {
        listSelectedCardToBurn.Clear();
        SetSelectedHero(CharacterActionManager.Instance.GetTargetCharacter());
        heroCardSelectionDict[selectedHero].SetupDiscardedCardsToBurn();
    }

    public void SetupDiscardedCardsLongRest()
    {
        if (TurnManager.Instance.GetCurrentCharacterTurn() is BaseHeroCharacter hero)
        {
            SetSelectedHero(hero);
            listSelectedCardToBurn.Clear();
            heroCardSelectionDict[selectedHero].SetupDiscardedCardsToBurn();
        }
    }

    public void UnselectAllCards(BaseHeroCharacter hero)
    {
        // SetSelectedHero(CharacterActionManager.Instance.GetTargetCharacter());
        heroCardSelectionDict[hero].UnselectAllCards();
    }

    #region Getters and Setters
    public BaseHeroCharacter GetSelectedHero() => selectedHero;
    public HashSet<HeroActionCard> GetHeroActionCard(BaseHeroCharacter hero) => heroActionCardDict[hero];
    public List<HeroActionCard> GetListCardToBurn() => listSelectedCardToBurn;
    public int GetHeroInitiativeValue(BaseHeroCharacter hero) => heroInitiativeDict[hero];

    public void SetSelectedHero(BaseHeroCharacter character)
    {
        selectedHero = character;
        ChangeTab();
        OnSelectedHeroForActionCardChanged?.Invoke(this, selectedHero);
        // SetSelectedAction(selectedCharacter.GetAction<BaseMoveAction>());
    }
    #endregion 

    public void OnClickEndSelectionAction()
    {
        foreach (BaseHeroCharacter hero in heroInitiativeDict.Keys.ToList())
        {
            int initiativeValue = heroInitiativeDict[hero];
            hero.SetInitiativeValue(initiativeValue);
            foreach(HeroActionCard card in GetHeroActionCard(hero))
            {
                hero.DiscardCard(card);
                heroCardSelectionDict[hero].Reset();
            }
        }
        foreach(BaseEnemyCharacter uniqueEnemy in CharacterManager.Instance.GetListUniqueEnemy())
        {
            EnemyActionCard randomCard = uniqueEnemy.GetRandomCard();
            OnEnemyCardSelected?.Invoke(this, new OnCardSelectedEventArgs
            {
                enemy = uniqueEnemy,
                enemyActionCard = randomCard,
                initiativeValue = randomCard.InitiativeValue
            });
            // uniqueEnemy.SetupAction(randomCard);
            foreach(BaseEnemyCharacter enemy in CharacterManager.Instance.GetListEnemy())
            {
                // if (enemy == uniqueEnemy && enemy.IsEliteEnemy == uniqueEnemy.IsEliteEnemy) continue;
                if (enemy.GetType() == uniqueEnemy.GetType() && enemy.IsEliteEnemy == uniqueEnemy.IsEliteEnemy)
                {
                    EnemyActionCard enemyCard = enemy.GetCardByName(randomCard.GetName());
                    enemy.SetupAction(enemyCard);
                }
            }
        }


        // 1. Gom tất cả hero + enemy
        List<BaseCharacter> allCharacters = new List<BaseCharacter>();
        allCharacters.AddRange(CharacterManager.Instance.GetListHero());
        allCharacters.AddRange(CharacterManager.Instance.GetListEnemy());

        // 2. Sort theo initiative nhỏ → lớn
        List<BaseCharacter> sortedCharacters = allCharacters
            .OrderBy(c => c.GetInitiativeValue())
            .ThenBy(c => c is BaseEnemyCharacter) 
            .ToList();

        // 3. Add vào queue
        foreach (BaseCharacter character in sortedCharacters)
        {
            TurnManager.Instance.GetTurnQueue().Enqueue(character);
        }
        OnConfirmSelection?.Invoke();
    }
    
    public void Reset()
    {
        listActionCardPreselectVisual.Clear();
        listSelectedCardToBurn.Clear();
        foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
        {
            heroActionCardDict[hero] = new();
            heroCardSelectionDict[hero].Reset();
            heroInitiativeDict[hero] = 100;
        }
    }

    private void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }

    public void AddCardToBurn(HeroActionCard heroActionCard)
    {
        listSelectedCardToBurn.Add(heroActionCard);
    }

    public void ClearListSelectedCardToBurn()
    {
        listSelectedCardToBurn.Clear();
    }
}