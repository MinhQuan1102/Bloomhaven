using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterActionManager : Singleton<CharacterActionManager>
{
    public event EventHandler<BaseCharacter> OnActingCharacterChanged;
    public event Action<GridPosition, GridPosition> OnGridPositionChanged;
    public event Action<GridPosition> OnInvalidGridPositionSelected;
    public event EventHandler OnSelectedActionChanged;
    public event Action<EActionCardType> OnCurrentActionCompleted;
    public event EventHandler OnAllActionsCompleted;

    private readonly EGameState[] listValidGameStateToTakeAction = new EGameState[]
    {
        EGameState.AbilitySelection,
        EGameState.TargetSelection,
        EGameState.ConfirmTarget
    };
    private BaseCharacter actingCharacter;
    private BaseHeroCharacter targetCharacter;
    private BaseAction selectedAction;
    private BaseAction currentActionInQueue;
    private HeroActionCard selectedActionCard;
    private EActionCardType actionCardType;
    private GridPosition currentGridPosition;
    private bool isCurrentCardBurnAfterUse;
    private bool isCurrentCardOnGoingEffect;
    private int damageDealt;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged; 
        ActionCardVisual.OnBasicAttackClicked += ActionCardVisual_OnBasicAttackClicked;
        ActionCardVisual.OnBasicMoveClicked += ActionCardVisual_OnBasicMoveClicked;
        ActionCardVisual.OnTopActionClicked += ActionCardVisual_OnTopActionClicked;
        ActionCardVisual.OnBottomActionClicked += ActionCardVisual_OnBottomActionClicked;
        BaseHeroCharacter.OnBeforeDamageTaken += BaseHeroCharacter_OnBeforeDamageTaken;

        // SingleGridVisual.OnTriggerUp += SingleGridVisual_OnTriggerUp;

        // SetSelectedCharacter(TurnManager.Instance.GetCurrentCharacterTurn());
    }

    private void Update()
    {
        HighlightHoveredGrid();   
        if (selectedAction == null) return;
        HandleSelectedAction();
    }

    private void HandleSelectedAction()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (!listValidGameStateToTakeAction.Contains(GameStateManager.Instance.GetGameState())) return;
        if (!selectedAction.CanPerformAction(out string message)) return;
        if (InputManager.Instance.IsMouseButtonDown())
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            if (!selectedAction.IsValidGridPosition(mouseGridPosition)) return;
            selectedAction.TakeAction(mouseGridPosition, ExecuteNextAction);
            // OnActionStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void HighlightHoveredGrid()
    {
        GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
        if (!LevelGrid.Instance.IsValidGridPosition(mouseGridPosition))
        {
            OnInvalidGridPositionSelected(currentGridPosition);
            currentGridPosition = default;
            return;
        }
        if (mouseGridPosition != currentGridPosition)
        {
            OnGridPositionChanged(mouseGridPosition, currentGridPosition);
            currentGridPosition = mouseGridPosition;
            if (LevelGrid.Instance.HasAnyCharacterOnGridPosition(mouseGridPosition)
                && LevelGrid.Instance.GetCharacterAtGridPosition(mouseGridPosition).IsEnemy()
            )
            {
                EnemyPreviewVisual enemyPreviewVisual = UIInGameManager.Instance.GetEnemyPreviewVisual();
                enemyPreviewVisual.gameObject.SetActive(true);
                enemyPreviewVisual.SetInfo(LevelGrid.Instance.GetCharacterAtGridPosition(mouseGridPosition));
            }
            else
            {
                UIInGameManager.Instance.GetEnemyPreviewVisual().gameObject.SetActive(false);
            }

            if (LevelGrid.Instance.HasAnyGridContentOnGridPosition(mouseGridPosition)
            )
            {
                GridContentPreviewVisual gridContentPreviewVisual = UIInGameManager.Instance.GetGridContentPreviewVisual();
                gridContentPreviewVisual.gameObject.SetActive(true);
                gridContentPreviewVisual.SetInfo(LevelGrid.Instance.GetGridContentAtGridPosition(mouseGridPosition));
            }
            else
            {
                UIInGameManager.Instance.GetGridContentPreviewVisual().gameObject.SetActive(false);
            }
        }
        // else
        // {
        //     UIInGameManager.Instance.GetEnemyPreviewVisual().gameObject.SetActive(false);
        // }
    }

   


    #region Observer
    private void TurnManager_OnTurnChanged(BaseCharacter currentCharacterTurn, BaseCharacter prevCharacterTurn)
    {
        if (currentCharacterTurn == null) return;
        SetActingCharacter(currentCharacterTurn);
    }

    private void ActionCardVisual_OnBasicAttackClicked(bool isTopActionCard, HeroActionCard card)
    {
        actionCardType = isTopActionCard ? EActionCardType.TopTop : EActionCardType.BottomTop;
        selectedActionCard = card;
        isCurrentCardBurnAfterUse = false;
        BaseActionData attackActionData = new BaseActionData(actingCharacter.GetAction<BaseAttackAction>());
        attackActionData.Range = 1;
        attackActionData.AttackAction.Damage = 2;
        actingCharacter.EnqueueAction(attackActionData);
        ExecuteNextAction();
    }

    private void ActionCardVisual_OnBasicMoveClicked(bool isTopActionCard, HeroActionCard card)
    {
        actionCardType = isTopActionCard ? EActionCardType.TopBottom : EActionCardType.BottomBottom;
        selectedActionCard = card;
        isCurrentCardBurnAfterUse = false;
        BaseActionData moveActionData = new BaseActionData(actingCharacter.GetAction<BaseMoveAction>());
        moveActionData.Range = 2;
        actingCharacter.EnqueueAction(moveActionData);
        ExecuteNextAction();
    }


    private void ActionCardVisual_OnTopActionClicked(bool isTopActionCard, HeroActionCard card)
    {
        actionCardType = isTopActionCard ? EActionCardType.TopTop : EActionCardType.BottomTop;
        selectedActionCard = card;
        isCurrentCardBurnAfterUse = card.IsBurnedAfterUseTop;
        isCurrentCardOnGoingEffect = card.IsOnGoingEffectTop;
     
        List<BaseActionData> listActionData = card.GetListCardActionTop();
        foreach(BaseActionData actionData in listActionData)
        {
            actingCharacter.EnqueueAction(actionData);
        }
        ExecuteNextAction();
        
    }

    private void ActionCardVisual_OnBottomActionClicked(bool isTopActionCard, HeroActionCard card)
    {
        actionCardType = isTopActionCard ? EActionCardType.TopBottom : EActionCardType.BottomBottom;
        selectedActionCard = card;
        isCurrentCardBurnAfterUse = card.IsBurnedAfterUseBottom;
        isCurrentCardOnGoingEffect = card.IsOnGoingEffectBottom;

        List<BaseActionData> listActionData = card.GetListCardActionBottom();
        foreach(BaseActionData actionData in listActionData)
        {
            actingCharacter.EnqueueAction(actionData);
        }
        ExecuteNextAction();
    }

    public void LootAtEndTurn(GridPosition gridPosition)
    {
        SetSelectedAction(actingCharacter.GetAction<LootAction>());
        if (selectedAction is LootAction lootAction)
        {
            lootAction.ActLooting(); 
        }
        GridContent gridContent = LevelGrid.Instance.GetGridContentAtGridPosition(gridPosition);
        if (gridContent is ILootable lootable)
        {
            lootable.Loot(actingCharacter, () => TurnManager.Instance.NextTurn());
        }
    }

    public void HealLongRest()
    {
        SetSelectedAction(actingCharacter.GetAction<HealAction>());
        if (selectedAction is HealAction healAction)
        {
            healAction.HealLongRest(() => TurnManager.Instance.NextTurn());
            healAction.ConfirmAction(); 
        }
    }

    private void BaseHeroCharacter_OnBeforeDamageTaken(object sender, int damage)
    {
        if (sender is BaseHeroCharacter hero)
        {
            SetTargetCharacter(hero);
        }
        damageDealt = damage;
    }
    #endregion

    public void ExecuteNextAction()
    {
        Debug.Log(actingCharacter.GetName() + " ExecuteNextAction");
        Queue<BaseActionData> actionQueue = actingCharacter.GetActionQueue();
        bool isEnemy = actingCharacter.IsEnemy();

        // Nếu không còn action
        if (actionQueue.Count == 0)
        {
            HandleEmptyQueue(isEnemy);
            return;
        }

        // Có action → xử lý action đầu tiên
        ExecuteActionFromQueue(actionQueue);
    }

    private void HandleEmptyQueue(bool isEnemy)
    {
        Debug.Log(actingCharacter.GetName() + "HandleEmptyQueue");
        if (isEnemy)
        {
        Debug.Log(actingCharacter.GetName() + "NEXT TURN");
            // Enemy xong hành động → chuyển lượt
            DOVirtual.DelayedCall(0.5f, () => TurnManager.Instance.NextTurn());
        }
        else
        {
            // Player thì dừng và chờ input
            if (actingCharacter is BaseHeroCharacter hero)
            {
                if (isCurrentCardOnGoingEffect)
                {
                    hero.AddOngoingEffectCard(selectedActionCard);
                } 
                else if (isCurrentCardBurnAfterUse)
                {
                    hero.BurnCard(selectedActionCard);
                }

                if (hero.GetRemainingActionCount() == 0)
                {
                    Debug.Log("OnAllActionsCompleted");
                    OnAllActionsCompleted?.Invoke(this, EventArgs.Empty);
                    // actionDoneCount = 0;
                }
                else
                {
                    OnCurrentActionCompleted?.Invoke(actionCardType);
                }
            }
            return;
        }
    }

    private void ExecuteActionFromQueue(Queue<BaseActionData> actionQueue)
    {
        BaseActionData nextAction = actionQueue.Dequeue();
        BaseAction nextBaseAction = nextAction.BaseAction;
        // Debug.Log("NAME OF ACTION: " + nextBaseAction.GetActionName());
        SetSelectedAction(nextBaseAction);
        SetupActionData(nextAction);
        currentActionInQueue = nextBaseAction;

        // Nếu là enemy → AI quyết định rồi callback tiếp tục
        if (actingCharacter.IsEnemy())
        {
            if (!actingCharacter.IsAlive())
            {
                ExecuteNextAction();
            }
            else
            {
                DOVirtual.DelayedCall(1.25f, () =>
                {
                    actingCharacter
                        .GetComponent<EnemyAI>()
                        .TakeEnemyAIAction(ExecuteNextAction);
                });
                
            }
        }
    }

    public void SkipAction()
    {
        if (actingCharacter is BaseHeroCharacter hero)
        {
            // hero.ClearActionQueue();
            if (actingCharacter.IsActionQueueEmpty())
            {
                hero.IncreaseActionDoneCount();
            }
            else
            {
                UIInGameManager.Instance.SetActiveNotiMessage(true, "Select target"); 
            }

            // hero.DiscardCard(selectedActionCard);
        }
        ExecuteNextAction();
    }

    private void SetupActionData(BaseActionData actionData)
    {
        selectedAction.Setup(actionData);
        OnSelectedActionChanged?.Invoke(this, EventArgs.Empty);
    }


    #region Getters & Setters
    public BaseCharacter GetActingCharacter() => actingCharacter;
    public BaseHeroCharacter GetTargetCharacter() => targetCharacter;
    public BaseAction GetSelectedAction() => selectedAction;
    public BaseAction GetCurrentActionInQueue() => currentActionInQueue;
    public int GetDamageDealt() => damageDealt;
    public bool IsEnemyTurn() => actingCharacter.IsEnemy();
    public void SetIsBurnCard(bool isBurnCard) => this.isCurrentCardBurnAfterUse = isBurnCard;



    public void SetActingCharacter(BaseCharacter character)
    {
        actingCharacter = character;
        OnActingCharacterChanged?.Invoke(this, actingCharacter);
        // SetSelectedAction(selectedCharacter.GetAction<BaseMoveAction>());
    }

    public void SetTargetCharacter(BaseHeroCharacter character)
    {
        targetCharacter = character;
        // SetSelectedAction(selectedCharacter.GetAction<BaseMoveAction>());
    }

    public void SetSelectedAction(BaseAction baseAction, bool isResetAction = true)
    {
        selectedAction = baseAction;
        if (selectedAction != null && isResetAction)
        {
            selectedAction.ResetAction();
        }
        // OnSelectedActionChanged?.Invoke(this, EventArgs.Empty);
        UIInGameManager.Instance.SetActiveNotiMessage(false);
    }
    #endregion
}
