using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Button = UnityEngine.UI.Button;

public class UIInGameManager : Singleton<UIInGameManager>
{
    public event Action OnContinueClicked;
    public event Action OnEndSelectionClicked;
    public event Action OnUndoActionClicked;
    public event Action OnSkipActionClicked;
    public event Action OnConfirmTargetClicked;
    public event Action OnClearTargetClicked;
    public event Action OnEndTurnClicked;
    public event Action OnReceiveDamageClicked;
    public event Action OnRemove1CardClicked;
    public event Action OnRemove2DiscardedCardClicked;
    public event Action OnCardLongRestClicked;
    public event Action OnPerformLongRestClicked;
    public event Action OnBurnCardShortRestClicked;
    public event Action OnBurnCardLongRestClicked;
    public event Action OnRedrawClicked;
    public event Action OnBurnCardTakeDamageClicked;
    public event Action OnChooseAnotherCardClicked;
    public event Action OnChooseAnotherCardLongRestClicked;

    [SerializeField] private NotificationMessage notificationMessage;
    [SerializeField] private GameMessageVisual gameMessageVisual;
    [SerializeField] private ActionCardVisual topActionCardVisual;
    [SerializeField] private ActionCardVisual bottomActionCardVisual;
    [SerializeField] private ActionCardVisual restBurnCardVisual;
    [SerializeField] private ActionCardVisual[] listTakeDamageBurnCardVisual;

    [SerializeField] private Transform transformDeckSelection;
    [SerializeField] private Transform transformCardSelection;
    [SerializeField] private Transform transformAbilitySelection;
    [SerializeField] private Transform transformShortRest;
    [SerializeField] private Transform transformLongRest;
    [SerializeField] private Transform transformBurnCard;
    [SerializeField] private Transform transformCardPreview;
    [SerializeField] private Transform transformEnemyAction;
    [SerializeField] private SettingsVisual transformSettings;
    [SerializeField] private LevelResultVisual transformLevelResult;

    [SerializeField] private ActionButtonVisual buttonStartGame;
    [SerializeField] private ActionButtonVisual buttonEndSelection;
    [SerializeField] private ActionButtonVisual buttonUndoAction;
    [SerializeField] private ActionButtonVisual buttonConfirmTarget;
    [SerializeField] private ActionButtonVisual buttonSkipAction;
    [SerializeField] private ActionButtonVisual buttonClearTarget;
    [SerializeField] private ActionButtonVisual buttonEndTurn;
    [SerializeField] private ActionButtonVisual buttonRemove1Card;
    [SerializeField] private ActionButtonVisual buttonRemove2DiscardedCards;
    [SerializeField] private ActionButtonVisual buttonReceiveDamage;
    [SerializeField] private Button buttonCardLongRest;
    [SerializeField] private ActionButtonVisual buttonPerformLongRest;
    [SerializeField] private ActionButtonVisual buttonBurnCardShortRest;
    [SerializeField] private ActionButtonVisual buttonBurnCardLongRest;
    [SerializeField] private ActionButtonVisual buttonRedraw;
    [SerializeField] private ActionButtonVisual buttonBurnCardTakeDamage;
    [SerializeField] private ActionButtonVisual buttonChooseAnotherCard;
    [SerializeField] private ActionButtonVisual buttonChooseAnotherCardLongRest;
    [SerializeField] private ActionButtonVisual buttonContinue;
    [SerializeField] private EnemyActionCardVisual enemyActionCardVisual;
    [SerializeField] private ActionCardVisual heroActionCardVisual;
    [SerializeField] private EnemyPreviewVisual enemyPreviewVisual;
    [SerializeField] private GridContentPreviewVisual gridContentPreviewVisual;
    private EActionCardType currentCardType;

    protected override void Awake()
    {
        base.Awake();
        enemyActionCardVisual.gameObject.SetActive(false);
        heroActionCardVisual.gameObject.SetActive(false);
        enemyPreviewVisual.gameObject.SetActive(false);
        gridContentPreviewVisual.gameObject.SetActive(false);
        // SetEnableActionButton(EActionButtonType.ShortRest, false);
        // SetEnableActionButton(EActionButtonType.LongRest, false);
    }

    private void Start()
    {
        GameStateManager.Instance.OnGameStateChanged += GameStateManager_OnGameStateChanged;
        CharacterActionManager.Instance.OnCurrentActionCompleted += CharacterActionManager_OnCurrentActionCompleted;
        ActionCardVisual.OnBasicAttackClicked += ActionCardVisual_OnTopActionClicked;
        ActionCardVisual.OnBasicMoveClicked += ActionCardVisual_OnBottomActionClicked;
        ActionCardVisual.OnTopActionClicked += ActionCardVisual_OnTopActionClicked;
        ActionCardVisual.OnBottomActionClicked += ActionCardVisual_OnBottomActionClicked;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged;
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged;
        HideAllActionButtons();
        AddButtonListeners();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            transformSettings.gameObject.SetActive(!transformSettings.gameObject.activeInHierarchy);
            Time.timeScale = transformSettings.gameObject.activeInHierarchy ? 0 : 1;
        }
    }

    public Transform GetTransformCardPreview() => transformCardPreview;
    public EnemyPreviewVisual GetEnemyPreviewVisual() => enemyPreviewVisual;
    public GridContentPreviewVisual GetGridContentPreviewVisual() => gridContentPreviewVisual;
    public EnemyActionCardVisual GetEnemyActionCardVisual() => enemyActionCardVisual;
    public ActionCardVisual GetHeroActionCardVisual() => heroActionCardVisual;
    public EActionCardType GetCurrentCardType() => currentCardType;

    #region Observers
    private void GameStateManager_OnGameStateChanged(EGameState state)
    {
        BaseHeroCharacter currentHeroCardSelection = CardSelectionManager.Instance.GetSelectedHero();
        BaseHeroCharacter targetHero = CharacterActionManager.Instance.GetTargetCharacter();
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        int damageDealt = CharacterActionManager.Instance.GetDamageDealt();
        HideAllContainers();
        HideAllActionButtons();
        switch(state)
        {
            case EGameState.DeckSelection:
                transformDeckSelection.gameObject.SetActive(true);
                SetActiveActionButton(EActionButtonType.StartGame, true);
                SetEnableActionButton(EActionButtonType.StartGame, false);
                SetActiveNotiMessage(true, "Deck Selection: Choose Deck of Ability cards for each hero"); 
                break;
            case EGameState.CardSelection:
                Debug.Log("EGameState.CardSelection");
                transformCardSelection.gameObject.SetActive(true);
                SetActiveActionButton(EActionButtonType.EndSelection, true);
                SetEnableActionButton(EActionButtonType.EndSelection, false);
                // buttonShortRest.button.interactable = currentHeroCardSelection.CanPerformRest();
                // buttonLongRest.button.interactable = currentHeroCardSelection.CanPerformRest();
                SetActiveNotiMessage(true, "Card Selection: For each hero, choose two ability cards or choose to rest"); 
                break;
            case EGameState.DisplayEnemyAction:
                transformEnemyAction.gameObject.SetActive(true);
                SetActiveNotiMessage(false);
                SetActiveActionButton(EActionButtonType.Continue, true);
                SetEnableActionButton(EActionButtonType.Continue, true);
                break;
            case EGameState.AbilitySelection:
                Debug.Log("EGameState.AbilitySelection");
                transformAbilitySelection.gameObject.SetActive(true);  
                int remainingActionCount = CharacterActionManager.Instance.GetActingCharacter().GetRemainingActionCount();
                if (remainingActionCount == 2)
                {
                    SetActiveNotiMessage(true, "Ability Selection: Activate one half of either card"); 
                } else if (remainingActionCount == 1)
                {
                    SetActiveNotiMessage(true, "Ability Selection: Activate alternate half of the remaining card"); 
                }
                // SetActiveActionButton(EActionButtonType.ConfirmAction, true);
                // SetActiveActionButton(EActionButtonType.SkipAction, true);
                // SetEnableActionButton(EActionButtonType.ConfirmAction, false);
                // SetEnableActionButton(EActionButtonType.SkipAction, false);
                break;
            case EGameState.TargetSelection:
                Debug.Log("EGameState.TargetSelection");
                transformAbilitySelection.gameObject.SetActive(true);  
                if (!selectedAction.CanPerformAction(out string message))
                {
                    SetActiveNotiMessage(true, message); 
                }
                else
                {
                    SetActiveNotiMessage(true, "Select target"); 
                }
                break;
            case EGameState.ConfirmTarget:
                Debug.Log("EGameState.ConfirmTarget");
                transformAbilitySelection.gameObject.SetActive(true);  
                SetActiveNotiMessage(true, "Confirm target"); 
                break;
            case EGameState.EnemyTurn:
                Debug.Log("EGameState.EnemyTurn");
                break;
            case EGameState.FinishAction:
                Debug.Log("EGameState.FinishAction");
                SetActiveNotiMessage(false, ""); 
                SetActiveActionButton(EActionButtonType.EndTurn, true);
                SetEnableActionButton(EActionButtonType.EndTurn, true);
                break;
            case EGameState.ShortRest:
                transformCardSelection.gameObject.SetActive(true);  
                transformShortRest.gameObject.SetActive(true);
                SetActiveActionButton(EActionButtonType.BurnCardShortRest, true);
                SetEnableActionButton(EActionButtonType.BurnCardShortRest, true);
                SetActiveActionButton(EActionButtonType.BurnCardLongRest, false);
                SetEnableActionButton(EActionButtonType.BurnCardLongRest, false);
                SetActiveActionButton(EActionButtonType.Redraw, true);
                SetEnableActionButton(EActionButtonType.Redraw, currentHeroCardSelection.CanPerformRedraw());
                break;
            case EGameState.LongRest:
                transformLongRest.gameObject.SetActive(true);
                buttonCardLongRest.gameObject.SetActive(true); 
                SetActiveActionButton(EActionButtonType.ConfirmLongRest, true);
                SetEnableActionButton(EActionButtonType.ConfirmLongRest, false);
                SetActiveNotiMessage(true, "Long Rest: Select an ability card to burn, then gain 2 health"); 
                break;
            case EGameState.PerformLongRest:
                transformLongRest.gameObject.SetActive(true);
                transformCardSelection.gameObject.SetActive(true); 
                buttonCardLongRest.gameObject.SetActive(false); 
                SetActiveActionButton(EActionButtonType.BurnCardShortRest, false);
                SetEnableActionButton(EActionButtonType.BurnCardShortRest, false);
                SetActiveActionButton(EActionButtonType.BurnCardLongRest, true);
                SetEnableActionButton(EActionButtonType.BurnCardLongRest, true);
                SetActiveActionButton(EActionButtonType.ChooseAnotherCardLongRest, true);
                SetEnableActionButton(EActionButtonType.ChooseAnotherCardLongRest, true);
                SetActiveNotiMessage(true, "Long Rest: Select an ability card to burn, then gain 2 health"); 
                break;
            case EGameState.DealDamage:
            case EGameState.Burn1AvaiableCard:
            case EGameState.Burn2DiscardedCards:
                SetActiveNotiMessage(true, "Deal Damage Phase: Choose To Take Damage, Burn 1 Avaiable Card or Burn 2 Discarded Card"); 
                SetEnableActionButton(EActionButtonType.ReceiveDamage, true);
                SetActiveActionButton(EActionButtonType.ReceiveDamage, true);
                SetTextActionButton(EActionButtonType.ReceiveDamage, "Receive " + damageDealt + " damage");
                SetEnableActionButton(EActionButtonType.Remove1Card, targetHero.CanPerformBurn1AvaiableCard());
                SetActiveActionButton(EActionButtonType.Remove1Card, true);
                SetEnableActionButton(EActionButtonType.Remove2DiscardedCard, targetHero.CanPerformBurn2DiscardedCards());
                SetActiveActionButton(EActionButtonType.Remove2DiscardedCard, true);
                break;
            default:
                break;
        }
    }

    private void ActionCardVisual_OnTopActionClicked(bool isTopActionCard, HeroActionCard card)
    {
        // Action Top lá trên -> Disable action Top lá dưới và action Bottom lá trên
        if (isTopActionCard)
        {
            currentCardType = EActionCardType.TopTop;
            bottomActionCardVisual.SetEnableTopButtons(false);
            // bottomActionCardVisual.SetEnableBottomButtons(false);
            topActionCardVisual.SetEnableBottomButtons(false);
        }
        // Action Top lá dưới -> Disable action Top lá trên và action bottom lá dưới
        else
        {
            currentCardType = EActionCardType.BottomTop;
            topActionCardVisual.SetEnableTopButtons(false);
            // bottomActionCardVisual.SetEnableTopButtons(false);
            bottomActionCardVisual.SetEnableBottomButtons(false);
        }
    }

    private void ActionCardVisual_OnBottomActionClicked(bool isTopActionCard, HeroActionCard card)
    {
        // Action Bottom lá trên -> disable action bottom lá dưới và action top lá trên
        if (isTopActionCard)
        {
            currentCardType = EActionCardType.TopBottom;
            bottomActionCardVisual.SetEnableBottomButtons(false);
            topActionCardVisual.SetEnableTopButtons(false);
            // topActionCardVisual.SetEnableBottomButtons(false);
        }
        // Action Bottom lá dưới -> disable action bottom lá trên và action top lá dưới
        else
        {
            currentCardType = EActionCardType.BottomBottom;
            // topActionCardVisual.SetEnableTopButtons(false);
            topActionCardVisual.SetEnableBottomButtons(false);
            bottomActionCardVisual.SetEnableTopButtons(false);
        }
    }


    private void TurnManager_OnTurnChanged(BaseCharacter current, BaseCharacter prev)
    {
        SetEnableAllActionCardButtons();
    }

    private void TurnManager_OnRoundChanged(object sender, int round)
    {
        if (GameResultManager.Instance.CurrentResult == GameResultManager.GameResult.Victory)
        {
            SetActiveGameMessage(true, "Victory");
            DOVirtual.DelayedCall(1f, () => transformLevelResult.gameObject.SetActive(true));
            transformLevelResult.Setup(true);
        }
        else if (GameResultManager.Instance.CurrentResult == GameResultManager.GameResult.Defeat)
        {
            SetActiveGameMessage(true, "Defeat");
            DOVirtual.DelayedCall(1f, () => transformLevelResult.gameObject.SetActive(true));
            transformLevelResult.Setup(false);
        }

    }

    public void UndoCardType(EActionCardType type)
    {
        switch(type)
        {
            case EActionCardType.TopTop:
                topActionCardVisual.SetEnableTopButtons(true);
                break;
            case EActionCardType.TopBottom:
                topActionCardVisual.SetEnableBottomButtons(true);
                break;
            case EActionCardType.BottomTop:
                bottomActionCardVisual.SetEnableTopButtons(true);
                break;
            case EActionCardType.BottomBottom:
                bottomActionCardVisual.SetEnableBottomButtons(true);
                break;
        }
    }

    private void CharacterActionManager_OnCurrentActionCompleted(EActionCardType type)
    {
        switch(type)
        {
            case EActionCardType.TopTop:
                topActionCardVisual.SetEnableTopButtons(false);
                break;
            case EActionCardType.TopBottom:
                topActionCardVisual.SetEnableBottomButtons(false);
                break;
            case EActionCardType.BottomTop:
                bottomActionCardVisual.SetEnableTopButtons(false);
                break;
            case EActionCardType.BottomBottom:
                bottomActionCardVisual.SetEnableBottomButtons(false);
                break;
        }
    }

    
    #endregion

    #region Cards
    public void SetInfoActionCardsForHero(BaseHeroCharacter hero)
    {
        HashSet<HeroActionCard> listCard = CardSelectionManager.Instance.GetHeroActionCard(hero);
        if (listCard.Count != 2) return;
        SetInfoTopActionCard(listCard.ElementAt(0));
        SetInfoBottomActionCard(listCard.ElementAt(1));
    }

    public void SetInfoTopActionCard(HeroActionCard card)
    {
        topActionCardVisual.SetInfo(card);
    }

    public void SetInfoBottomActionCard(HeroActionCard card)
    {
        bottomActionCardVisual.SetInfo(card);
    }

    public void SetInfoBurnCardRest(HeroActionCard card)
    {
        transformShortRest.gameObject.SetActive(true);
        restBurnCardVisual.SetInfo(card);
        restBurnCardVisual.SetReadOnlyAllButton();
        string burnCardText = "Burn " + card.Name;
        SetTextActionButton(EActionButtonType.BurnCardShortRest, burnCardText); 
        SetTextActionButton(EActionButtonType.BurnCardLongRest, burnCardText); 
    }

    public void SetInfoBurnCardTakeDamage(List<HeroActionCard> listCard)
    {
        foreach(ActionCardVisual cardVisual in listTakeDamageBurnCardVisual)
        {
            cardVisual.gameObject.SetActive(false);
        }
        for (int i = 0; i < listCard.Count; i++)
        {
            HeroActionCard heroActionCard = listCard[i];
            ActionCardVisual actionCardVisual = listTakeDamageBurnCardVisual[i];
            actionCardVisual.gameObject.SetActive(true);
            actionCardVisual.SetInfo(heroActionCard);
            actionCardVisual.SetReadOnlyAllButton();
            string burnCardText = "Burn " + heroActionCard.Name;
            SetTextActionButton(EActionButtonType.BurnCardTakeDamage, burnCardText); 
        }
    }
    #endregion

    public void SetActiveNotiMessage(bool isActive, string message = "")
    {
        if (isActive)
        {
            notificationMessage.Show();
            notificationMessage.SetMessage(message);
        }
        else
        {
            notificationMessage.Hide();
        }
    }

    public void SetActiveGameMessage(bool isActive, string message = "")
    {
        if (isActive)
        {
            gameMessageVisual.Show();
            gameMessageVisual.SetMessage(message);
            DOVirtual.DelayedCall(1.25f, () => SetActiveGameMessage(false));
        }
        else
        {
            gameMessageVisual.Hide();
        }
    }

    public void SetEnableAllActionCardButtons()
    {
        topActionCardVisual.SetEnableAllButtons(true);
        bottomActionCardVisual.SetEnableAllButtons(true);
    }

    #region Buttons
    public void SetActiveActionButton(EActionButtonType type, bool isActive)
    {
        switch (type)
        {
            case EActionButtonType.StartGame:
                buttonStartGame.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.EndSelection:
                buttonEndSelection.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.UndoAction:
                buttonUndoAction.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ConfirmTarget:
                buttonConfirmTarget.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.SkipAction:
                buttonSkipAction.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ClearTarget:
                buttonClearTarget.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.EndTurn:
                buttonEndTurn.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ReceiveDamage:
                buttonReceiveDamage.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.Remove1Card:
                buttonRemove1Card.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.Remove2DiscardedCard:
                buttonRemove2DiscardedCards.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.BurnCardShortRest:
                buttonBurnCardShortRest.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.BurnCardLongRest:
                buttonBurnCardLongRest.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ConfirmLongRest:
                buttonPerformLongRest.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.Redraw:
                buttonRedraw.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.BurnCardTakeDamage:
                buttonBurnCardTakeDamage.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ChooseAnotherCard:
                buttonChooseAnotherCard.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.ChooseAnotherCardLongRest:
                buttonChooseAnotherCardLongRest.gameObject.SetActive(isActive);
                break;
            case EActionButtonType.Continue:
                buttonContinue.gameObject.SetActive(isActive);
                break;
        }
    }

    public void SetEnableActionButton(EActionButtonType type, bool isInteractable)
    {
        switch (type)
        {
            case EActionButtonType.StartGame:
                buttonStartGame.button.interactable = isInteractable;
                break;
            case EActionButtonType.EndSelection:
                buttonEndSelection.button.interactable = isInteractable;
                break;
            case EActionButtonType.UndoAction:
                buttonUndoAction.button.interactable = isInteractable;
                break;
            case EActionButtonType.ConfirmTarget:
                buttonConfirmTarget.button.interactable = isInteractable;
                break;
            case EActionButtonType.SkipAction:
                buttonSkipAction.button.interactable = isInteractable;
                break;
            case EActionButtonType.ClearTarget:
                buttonClearTarget.button.interactable = isInteractable;
                break;
            case EActionButtonType.EndTurn:
                buttonEndTurn.button.interactable = isInteractable;
                break;
            case EActionButtonType.ReceiveDamage:
                buttonReceiveDamage.button.interactable = isInteractable;
                break;
            case EActionButtonType.Remove1Card:
                buttonRemove1Card.button.interactable = isInteractable;
                break;
            case EActionButtonType.Remove2DiscardedCard:
                buttonRemove2DiscardedCards.button.interactable = isInteractable;
                break;
            case EActionButtonType.ConfirmLongRest:
                buttonPerformLongRest.button.interactable = isInteractable;
                break;
            case EActionButtonType.BurnCardShortRest:
                buttonBurnCardShortRest.button.interactable = isInteractable;
                break;
            case EActionButtonType.BurnCardLongRest:
                buttonBurnCardLongRest.button.interactable = isInteractable;
                break;
            case EActionButtonType.Redraw:
                buttonRedraw.button.interactable = isInteractable;
                break;
            case EActionButtonType.BurnCardTakeDamage:
                buttonBurnCardTakeDamage.button.interactable = isInteractable;
                break;
            case EActionButtonType.ChooseAnotherCard:
                buttonChooseAnotherCard.button.interactable = isInteractable;
                break;
            case EActionButtonType.ChooseAnotherCardLongRest:
                buttonChooseAnotherCardLongRest.button.interactable = isInteractable;
                break;
            case EActionButtonType.Continue:
                buttonContinue.button.interactable = isInteractable;
                break;
        }
    }

    public void SetTextActionButton(EActionButtonType type, string content)
    {
        switch (type)
        {
            case EActionButtonType.EndSelection:
                buttonEndSelection.text.text = content;
                break;
            case EActionButtonType.UndoAction:
                buttonUndoAction.text.text = content;
                break;
            case EActionButtonType.ConfirmTarget:
                buttonConfirmTarget.text.text = content;
                break;
            case EActionButtonType.SkipAction:
                buttonSkipAction.text.text = content;
                break;
            case EActionButtonType.ClearTarget:
                buttonClearTarget.text.text = content;
                break;
            case EActionButtonType.EndTurn:
                buttonEndTurn.text.text = content;
                break;
            case EActionButtonType.ReceiveDamage:
                buttonReceiveDamage.text.text = content;
                break;
            case EActionButtonType.Remove1Card:
                buttonRemove1Card.text.text = content;
                break;
            case EActionButtonType.Remove2DiscardedCard:
                buttonRemove2DiscardedCards.text.text = content;
                break;
            case EActionButtonType.ConfirmLongRest:
                buttonPerformLongRest.text.text = content;
                break;
            case EActionButtonType.BurnCardShortRest:
                buttonBurnCardShortRest.text.text = content;
                break;
            case EActionButtonType.BurnCardLongRest:
                buttonBurnCardLongRest.text.text = content;
                break;
            case EActionButtonType.Redraw:
                buttonRedraw.text.text = content;
                break;
            case EActionButtonType.BurnCardTakeDamage:
                buttonBurnCardTakeDamage.text.text = content;
                break;
            case EActionButtonType.ChooseAnotherCard:
                buttonChooseAnotherCard.text.text = content;
                break;
        }
    }

    public void HideAllActionButtons()
    {
        foreach (EActionButtonType type in Enum.GetValues(typeof(EActionButtonType)))
        {
            SetActiveActionButton(type, false);
        }
    }

    public void DisableAllActionButtons()
    {
        foreach (EActionButtonType type in Enum.GetValues(typeof(EActionButtonType)))
        {
            SetEnableActionButton(type, false);
        }
    }

    public void RetitleButton(Button button, string newTitle)
    {
        TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
        {
            text.text = newTitle;
        }
    }

    private void AddButtonListeners()
    {
        buttonEndSelection.button.onClick.AddListener(() => OnEndSelectionClicked?.Invoke());
        buttonUndoAction.button.onClick.AddListener(() => OnUndoActionClicked?.Invoke());
        buttonConfirmTarget.button.onClick.AddListener(() => OnConfirmTargetClicked?.Invoke());
        buttonSkipAction.button.onClick.AddListener(() => OnSkipActionClicked?.Invoke());
        buttonClearTarget.button.onClick.AddListener(() => OnClearTargetClicked?.Invoke());
        buttonEndTurn.button.onClick.AddListener(() => OnEndTurnClicked?.Invoke());
        buttonRemove1Card.button.onClick.AddListener(() => OnRemove1CardClicked?.Invoke());
        buttonRemove2DiscardedCards.button.onClick.AddListener(() => OnRemove2DiscardedCardClicked?.Invoke());
        buttonReceiveDamage.button.onClick.AddListener(() => OnReceiveDamageClicked?.Invoke());
        // buttonShortRest.button.onClick.AddListener(() => OnShortRestClicked?.Invoke());
        buttonCardLongRest.onClick.AddListener(() => OnCardLongRestClicked?.Invoke());
        buttonPerformLongRest.button.onClick.AddListener(() => OnPerformLongRestClicked?.Invoke());
        buttonBurnCardShortRest.button.onClick.AddListener(() => OnBurnCardShortRestClicked?.Invoke());
        buttonBurnCardLongRest.button.onClick.AddListener(() => OnBurnCardLongRestClicked?.Invoke());
        buttonRedraw.button.onClick.AddListener(() => OnRedrawClicked?.Invoke());
        buttonBurnCardTakeDamage.button.onClick.AddListener(() => OnBurnCardTakeDamageClicked?.Invoke());
        buttonChooseAnotherCard.button.onClick.AddListener(() => OnChooseAnotherCardClicked?.Invoke());
        buttonChooseAnotherCardLongRest.button.onClick.AddListener(() => OnChooseAnotherCardClicked?.Invoke());
        buttonContinue.button.onClick.AddListener(() => OnContinueClicked?.Invoke());
    }
    #endregion
    


    public void ShowCardSelectionContainer()
    {
        transformCardSelection.gameObject.SetActive(true);
    }

    public void SetActiveBurnCardContainer(bool isActive)
    {
        transformBurnCard.gameObject.SetActive(isActive);
        SetActiveActionButton(EActionButtonType.BurnCardTakeDamage, true);
        SetEnableActionButton(EActionButtonType.BurnCardTakeDamage, true);
        SetActiveActionButton(EActionButtonType.ChooseAnotherCard, true);
        SetEnableActionButton(EActionButtonType.ChooseAnotherCard, true);
    }

    private void HideAllContainers()
    {
        transformDeckSelection.gameObject.SetActive(false);
        transformCardSelection.gameObject.SetActive(false);
        transformAbilitySelection.gameObject.SetActive(false);
        transformShortRest.gameObject.SetActive(false);
        transformLongRest.gameObject.SetActive(false);
        transformEnemyAction.gameObject.SetActive(false);
    }
}