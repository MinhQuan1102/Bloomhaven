using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class UIController : MonoBehaviour
{
    private UIInGameManager uiManager;
    private GameStateManager gameStateManager;
    private CharacterActionManager characterActionManager;
    private CardSelectionManager cardSelectionManager;
    private BaseCharacter ActingCharacter => characterActionManager.GetActingCharacter();
    private BaseHeroCharacter TargetCharacter => characterActionManager.GetTargetCharacter();
    private BaseAction SelectedAction => characterActionManager.GetSelectedAction();

    private void Start()
    {
        uiManager = UIInGameManager.Instance;
        gameStateManager = GameStateManager.Instance;
        characterActionManager = CharacterActionManager.Instance;
        cardSelectionManager = CardSelectionManager.Instance;
        RegisterUIEvents();
    }

    private void OnDestroy()
    {
        UnregisterEvents();
    }

    #region Register / Unregister

    private void RegisterUIEvents()
    {
        if (uiManager == null) return;
        uiManager.OnContinueClicked += HandleContinue;
        uiManager.OnEndSelectionClicked += HandleEndSelection;
        uiManager.OnUndoActionClicked += HandleUndoAction;
        uiManager.OnSkipActionClicked += HandleSkipAction;
        uiManager.OnConfirmTargetClicked += HandleConfirmTarget;
        uiManager.OnClearTargetClicked += HandleClearTarget;
        uiManager.OnEndTurnClicked += HandleEndTurn;
        uiManager.OnReceiveDamageClicked += HandleReceiveDamage;
        uiManager.OnRemove1CardClicked += HandleRemove1Card;
        uiManager.OnRemove2DiscardedCardClicked += HandleRemove2DiscardedCards;
        CharacterCardSelection.OnShortRestClicked += HandleShortRest;
        CharacterCardSelection.OnLongRestClicked += HandleLongRest;
        uiManager.OnCardLongRestClicked += HandleCardLongRest;
        uiManager.OnPerformLongRestClicked += HandlePerformLongRest;
        uiManager.OnBurnCardShortRestClicked += HandleBurnCardShortRest;
        uiManager.OnBurnCardLongRestClicked += HandleBurnCardLongRest;
        uiManager.OnRedrawClicked += HandleRedraw;
        uiManager.OnBurnCardTakeDamageClicked += HandleBurnCardToNegateDamage;
        uiManager.OnChooseAnotherCardClicked += HandleChooseAnotherCard;
        uiManager.OnChooseAnotherCardLongRestClicked += HandleChooseAnotherCardLongRest;
    }

    private void UnregisterEvents()
    {
        if (uiManager == null) return;

        uiManager.OnContinueClicked -= HandleContinue;
        uiManager.OnEndSelectionClicked -= HandleEndSelection;
        uiManager.OnUndoActionClicked -= HandleUndoAction;
        uiManager.OnSkipActionClicked -= HandleSkipAction;
        uiManager.OnConfirmTargetClicked -= HandleConfirmTarget;
        uiManager.OnClearTargetClicked -= HandleClearTarget;
        uiManager.OnEndTurnClicked -= HandleEndTurn;
        uiManager.OnReceiveDamageClicked -= HandleReceiveDamage;
        uiManager.OnRemove1CardClicked -= HandleRemove1Card;
        uiManager.OnRemove2DiscardedCardClicked -= HandleRemove2DiscardedCards;
        CharacterCardSelection.OnShortRestClicked -= HandleShortRest;
        CharacterCardSelection.OnLongRestClicked -= HandleLongRest;
        uiManager.OnCardLongRestClicked -= HandleCardLongRest;
        uiManager.OnPerformLongRestClicked -= HandlePerformLongRest;
        uiManager.OnBurnCardShortRestClicked -= HandleBurnCardShortRest;
        uiManager.OnBurnCardLongRestClicked -= HandleBurnCardLongRest;        
        uiManager.OnRedrawClicked -= HandleRedraw;
        uiManager.OnBurnCardTakeDamageClicked -= HandleBurnCardToNegateDamage;
        uiManager.OnChooseAnotherCardClicked -= HandleChooseAnotherCard;
        uiManager.OnChooseAnotherCardLongRestClicked -= HandleChooseAnotherCardLongRest;

    }

    #endregion

    #region UI Event Handlers

    private void HandleContinue()
    {
        TurnManager.Instance.NextTurn();
    }

    private void HandleEndSelection()
    {
        // Kết thúc chọn card
        cardSelectionManager.OnClickEndSelectionAction();
        gameStateManager.SetGameState(EGameState.DisplayEnemyAction);
    }

    private void HandleUndoAction()
    {
        // Quay lại bước trước
        BaseCharacter hero = characterActionManager.GetActingCharacter();
        BaseAction selectedAction = characterActionManager.GetSelectedAction();
        selectedAction.CancelAction();
        characterActionManager.SetIsBurnCard(false);
        gameStateManager.SetGameState(EGameState.AbilitySelection);
        if (hero.GetRemainingActionCount() == 2)
        {
            uiManager.SetEnableAllActionCardButtons();
        }
        else if (hero.GetRemainingActionCount() == 1)
        {
            EActionCardType currentCardType = uiManager.GetCurrentCardType();
            uiManager.UndoCardType(currentCardType);
            
        }
    }

    private void HandleSkipAction()
    {
        // Bỏ qua action
        characterActionManager.SkipAction();
        bool isButtonUndoEnable = ActingCharacter.IsActionQueueEmpty() && characterActionManager.GetSelectedAction() == null;
        uiManager.SetEnableActionButton(EActionButtonType.UndoAction, isButtonUndoEnable);
        uiManager.SetActiveActionButton(EActionButtonType.UndoAction, isButtonUndoEnable);
    }
    private void HandleConfirmTarget()
    {
        // Xác nhận target → execute action
        BaseAction selectedAction = characterActionManager.GetSelectedAction();
        selectedAction.ConfirmAction();
        // gameStateManager.SetGameState(EGameState.ExecuteAction);
    }

    private void HandleClearTarget()
    {
        // Clear target → quay lại chọn target
        SelectedAction.ClearTarget();
        gameStateManager.SetGameState(EGameState.TargetSelection);
        bool isButtonUndoEnable = ActingCharacter.IsActionQueueEmpty() && characterActionManager.GetSelectedAction() != null;
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmTarget, false);
        uiManager.SetActiveActionButton(EActionButtonType.ConfirmTarget, true);
        uiManager.SetEnableActionButton(EActionButtonType.UndoAction, isButtonUndoEnable);
        uiManager.SetActiveActionButton(EActionButtonType.UndoAction, isButtonUndoEnable);
        uiManager.SetEnableActionButton(EActionButtonType.SkipAction, true);
        uiManager.SetActiveActionButton(EActionButtonType.SkipAction, true);
    }

    private void HandleEndTurn()
    {
        // Long Rest
        if (ActingCharacter.IsLongRest())
        {
            characterActionManager.HealLongRest();
            return;
        }

        // Kết thúc lượt player
        GridPosition currentPosition = ActingCharacter.GetGridPosition();
        if (LevelGrid.Instance.HasAnyLootableOnGridPosition(currentPosition))
        {
            characterActionManager.LootAtEndTurn(currentPosition);
        }
        else
        {
            TurnManager.Instance.NextTurn();
        }
        // gameStateManager.SetGameState(EGameState.EnemyTurn);
    }

    private void HandleReceiveDamage()
    {
        // Debug / test flow
        int damageDealth = characterActionManager.GetDamageDealt();
        TargetCharacter.TakeDamage(damageDealth);
        if (!TargetCharacter.IsAlive())
        {
            return;
        }
        if (TargetCharacter != ActingCharacter)
        {
            ActingCharacter.GetAction<BaseAttackAction>().NextState();
        }
        else
        {
            if (characterActionManager.GetSelectedAction() is BaseAttackAction attackAction)
            {
                attackAction.NextState();
            } 
            else if (characterActionManager.GetSelectedAction() is BaseMoveAction)
            {
                ActingCharacter.GetAction<BaseMoveAction>().SetIsSteppingOnTrap(false);
            }
        }
    }

    private void HandleRemove1Card()
    {
        gameStateManager.SetGameState(EGameState.Burn1AvaiableCard);
        // cardSelectionManager.Reset();
        cardSelectionManager.SetupAvailableCardsToBurn();
        uiManager.ShowCardSelectionContainer();
        // Ví dụ: effect remove 1 card
        // gameStateManager.SetGameState(EGameState.RemoveCard);
    }

    private void HandleRemove2DiscardedCards()
    {
        gameStateManager.SetGameState(EGameState.Burn2DiscardedCards);
        // cardSelectionManager.Reset();
        cardSelectionManager.SetupDiscardedCardsToBurn();
        uiManager.ShowCardSelectionContainer();
        // Ví dụ: effect remove 2 discarded cards
        // gameStateManager.SetGameState(EGameState.RemoveDiscardedCards);
    }

    private void HandleShortRest()
    {
        gameStateManager.SetGameState(EGameState.ShortRest);
        BaseHeroCharacter hero = cardSelectionManager.GetSelectedHero();
        HeroActionCard randomCard = hero.GetRandomDiscardedCard();
        cardSelectionManager.ClearListSelectedCardToBurn();
        cardSelectionManager.AddCardToBurn(randomCard);
        uiManager.SetInfoBurnCardRest(randomCard);
        uiManager.SetActiveNotiMessage(false);
        
    }

    private void HandleLongRest()
    {
        // BaseHeroCharacter hero = cardSelectionManager.GetSelectedHero();
        // hero.SetInitiativeValue(99);
        cardSelectionManager.UpdateLongRestInitiativeValue();
        uiManager.SetActiveNotiMessage(false);
    }

    private void HandleCardLongRest()
    {
        if (TurnManager.Instance.GetCurrentCharacterTurn() is BaseHeroCharacter hero)
        {
            hero.BeforeHeal(2);
        }
        uiManager.SetEnableActionButton(EActionButtonType.ConfirmLongRest, true);
    }

    private void HandlePerformLongRest()
    {
        gameStateManager.SetGameState(EGameState.PerformLongRest);
        cardSelectionManager.ClearListSelectedCardToBurn();
        cardSelectionManager.SetupDiscardedCardsLongRest();

    }

    private void HandleBurnCardShortRest()
    {
        BaseHeroCharacter hero = cardSelectionManager.GetSelectedHero();
        hero.BurnCardRest();
        gameStateManager.SetGameState(EGameState.CardSelection);
        cardSelectionManager.InitCardSelectionVisual();
    }

    private void HandleBurnCardLongRest()
    {
        BaseHeroCharacter hero = cardSelectionManager.GetSelectedHero();
        hero.BurnCardRest();
        gameStateManager.SetGameState(EGameState.FinishAction);
    }

    private void HandleRedraw()
    {
        HandleShortRest();
        cardSelectionManager.GetSelectedHero().TakeDamage(1);
    }

    private void HandleBurnCardToNegateDamage()
    {
        foreach(HeroActionCard card in cardSelectionManager.GetListCardToBurn())
        {
            TargetCharacter.BurnCard(card);
        }
        TargetCharacter.BurnCardToNegateDamage();
        uiManager.SetActiveBurnCardContainer(false);
        if (TargetCharacter != ActingCharacter)
        {
            ActingCharacter.GetAction<BaseAttackAction>().NextState();
        }
        else
        {
            ActingCharacter.GetAction<BaseMoveAction>().SetIsSteppingOnTrap(false);
        }   
    }

    private void HandleChooseAnotherCard()
    {
        uiManager.SetActiveBurnCardContainer(false);
        cardSelectionManager.ClearListSelectedCardToBurn();
        cardSelectionManager.UnselectAllCards(characterActionManager.GetTargetCharacter());
    }

    private void HandleChooseAnotherCardLongRest()
    {
        uiManager.SetActiveBurnCardContainer(false);
        cardSelectionManager.ClearListSelectedCardToBurn();
        cardSelectionManager.UnselectAllCards(cardSelectionManager.GetSelectedHero());
    }

    #endregion
}
