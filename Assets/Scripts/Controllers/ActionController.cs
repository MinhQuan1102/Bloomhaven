using System;
using System.Collections.Generic;
using UnityEngine;

public class ActionController : MonoBehaviour
{
    private UIInGameManager uiManager;
    private GameStateManager gameStateManager;
    private CardSelectionManager cardSelectionManager;
    private CharacterActionManager characterActionManager;
    private CharacterManager characterManager;

    private void Start()
    {
        uiManager = UIInGameManager.Instance;
        gameStateManager = GameStateManager.Instance;
        cardSelectionManager = CardSelectionManager.Instance;
        characterActionManager = CharacterActionManager.Instance;
        characterManager = CharacterManager.Instance;
        RegisterEvents();
    }

    private void OnDestroy()
    {
        UnregisterEvents();
    }

    private void RegisterEvents()
    {
        characterActionManager.OnCurrentActionCompleted += CharacterActionManager_OnCurrentActionFinished;
        characterActionManager.OnAllActionsCompleted += CharacterActionManager_OnAllActionsCompleted;

        ActionCardVisual.OnBasicAttackClicked += ActionCardVisual_OnClicked;
        ActionCardVisual.OnBasicMoveClicked += ActionCardVisual_OnClicked;
        ActionCardVisual.OnTopActionClicked += ActionCardVisual_OnClicked;
        ActionCardVisual.OnBottomActionClicked += ActionCardVisual_OnClicked;

        BaseAction.OnSelectTarget += BaseAction_OnSelectTarget;
        BaseAction.OnClearTarget += BaseAction_OnClearTarget;
        BaseAction.OnCancelAction += BaseAction_OnCancelAction;
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;

        BaseMoveAction.OnSelectNewMovePosition += BaseMoveAction_OnSelectNewMovePosition;
        BaseMoveAction.OnAnyCharacterStartMoving += BaseMoveAction_OnAnyCharacterStartMoving;
        BaseMoveAction.OnAnyCharacterStopMoving += BaseAction_OnAnyActionCompleted;

        BaseHeroCharacter.OnBeforeDamageTaken += BaseHeroCharacter_OnBeforeDamageTaken;
    }

    private void UnregisterEvents()
    {
        characterActionManager.OnCurrentActionCompleted -= CharacterActionManager_OnCurrentActionFinished;
        characterActionManager.OnAllActionsCompleted -= CharacterActionManager_OnAllActionsCompleted;

        ActionCardVisual.OnBasicAttackClicked -= ActionCardVisual_OnClicked;
        ActionCardVisual.OnBasicMoveClicked -= ActionCardVisual_OnClicked;
        ActionCardVisual.OnTopActionClicked -= ActionCardVisual_OnClicked;
        ActionCardVisual.OnBottomActionClicked -= ActionCardVisual_OnClicked;

        BaseAction.OnSelectTarget -= BaseAction_OnSelectTarget;
        BaseAction.OnClearTarget -= BaseAction_OnClearTarget;
        BaseAction.OnCancelAction -= BaseAction_OnCancelAction;
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted -= BaseAction_OnAnyActionCompleted;

        BaseMoveAction.OnSelectNewMovePosition -= BaseMoveAction_OnSelectNewMovePosition;
        BaseMoveAction.OnAnyCharacterStartMoving -= BaseMoveAction_OnAnyCharacterStartMoving;
        BaseMoveAction.OnAnyCharacterStopMoving -= BaseAction_OnAnyActionCompleted;

        BaseHeroCharacter.OnBeforeDamageTaken -= BaseHeroCharacter_OnBeforeDamageTaken;

    }

    private void CharacterActionManager_OnCurrentActionFinished(EActionCardType actionCardType)
    {
        gameStateManager.SetGameState(EGameState.AbilitySelection);
    }

    private void CharacterActionManager_OnAllActionsCompleted(object sender, EventArgs e)
    {
        gameStateManager.SetGameState(EGameState.FinishAction);
    }

    private void ActionCardVisual_OnClicked(bool isTopActionCard, HeroActionCard card)
    {
        gameStateManager.SetGameState(EGameState.TargetSelection);
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, false);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.UndoAction, true);
        uiManager.SetActiveActionButton(EActionButtonType.UndoAction, true);
        uiManager.SetEnableActionButton(EActionButtonType.SkipAction, true);
        uiManager.SetActiveActionButton(EActionButtonType.SkipAction, true);
    }


    private void BaseAction_OnSelectTarget(List<GridPosition> list, int value, bool canSelectMoreTargets)
    {
        if (gameStateManager.GetGameState() == EGameState.EnemyTurn) return;
        gameStateManager.SetGameState(EGameState.ConfirmTarget);
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.ClearTarget, true);
        uiManager.SetActiveActionButton(EActionButtonType.ClearTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.SkipAction, true);
        uiManager.SetActiveActionButton(EActionButtonType.SkipAction, true);

        switch(characterActionManager.GetSelectedAction())
        {
            case BaseAttackAction attackAction:
                {
                    foreach(GridPosition gridPosition in list)
                    {
                        BaseCharacter baseCharacter = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
                        if (baseCharacter == null) continue;
                        if (!attackAction.IsInstantKill)
                        {
                            int shieldAmount = baseCharacter.GetShieldValue();
                            baseCharacter.BeforeTakeDamage(EDamageType.Attack, value - shieldAmount);
                        }
                    }   
                }
                break;
            case HealAction healAction:
                {
                    BaseCharacter baseCharacter = LevelGrid.Instance.GetCharacterAtGridPosition(list[0]);
                    baseCharacter.BeforeHeal(value);
                }
                break;
        }
    }

    private void BaseAction_OnClearTarget(object sender, EventArgs e)
    {
        ResetAllCharacterHealthDamageVisual();
    }

    private void BaseAction_OnCancelAction(object sender, EventArgs e)
    {
        ResetAllCharacterHealthDamageVisual();
    }


    private void BaseAction_OnAnyActionStarted(object sender, EventArgs e)
    {
        if (gameStateManager.GetGameState() == EGameState.EnemyTurn) return;
        uiManager.SetActiveNotiMessage(false);
        uiManager.HideAllActionButtons();
        ResetAllCharacterHealthDamageVisual(false);
    }

    private void BaseAction_OnAnyActionCompleted(object sender, EventArgs e)
    {
        if (gameStateManager.GetGameState() == EGameState.EnemyTurn) return;
        if (TurnManager.Instance.IsEnemyTurn())
        {
            gameStateManager.SetGameState(EGameState.EnemyTurn);
            return;
        }
        gameStateManager.SetGameState(EGameState.TargetSelection);
        bool IsActionQueueEmpty = characterActionManager.GetActingCharacter().IsActionQueueEmpty();
        bool hasFinishedMoving = characterActionManager.GetActingCharacter().HasFinishedMoving();
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, false);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.ClearTarget, false);
        uiManager.SetActiveActionButton(EActionButtonType.ClearTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.SkipAction, !IsActionQueueEmpty || !hasFinishedMoving);
        uiManager.SetActiveActionButton(EActionButtonType.SkipAction, true);
        ResetAllCharacterHealthDamageVisual();
    }

    #region Movement
    private void BaseMoveAction_OnSelectNewMovePosition(object sender, EventArgs e)
    {
        if (gameStateManager.GetGameState() == EGameState.EnemyTurn) return;
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, true);
    }


    private void BaseMoveAction_OnAnyCharacterStartMoving(object sender, EventArgs e)
    {
        if (gameStateManager.GetGameState() == EGameState.EnemyTurn) return;
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, false);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, false);
    }
    #endregion

    #region Attack
    private void BaseHeroCharacter_OnBeforeDamageTaken(object sender, int damage)
    {
        // BaseCharacter targetCharacter = characterActionManager.GetTargetCharacter();
        if (sender is BaseHeroCharacter hero)
        {
            gameStateManager.SetGameState(EGameState.DealDamage);
            uiManager.SetEnableActionButton(EActionButtonType.ReceiveDamage, true);
            uiManager.SetActiveActionButton(EActionButtonType.ReceiveDamage, true);
            uiManager.SetTextActionButton(EActionButtonType.ReceiveDamage, "Receive " + damage + " damage");
            uiManager.SetEnableActionButton(EActionButtonType.Remove1Card, hero.CanPerformBurn1AvaiableCard());
            uiManager.SetActiveActionButton(EActionButtonType.Remove1Card, true);
            uiManager.SetEnableActionButton(EActionButtonType.Remove2DiscardedCard, hero.CanPerformBurn2DiscardedCards());
            uiManager.SetActiveActionButton(EActionButtonType.Remove2DiscardedCard, true);
        }
    }
    #endregion

    private void ResetAllCharacterHealthDamageVisual(bool isHideText = true)
    {
        foreach(BaseCharacter character in characterManager.GetAllAliveCharacters())
        {
            character.ResetHealthDamageVisual(isHideText);
        }
    }
}