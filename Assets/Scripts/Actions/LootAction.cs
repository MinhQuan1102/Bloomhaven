using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class LootAction : BaseAction
{
    public event EventHandler OnStartActing;
    public event Action<int> OnGoldLooted;
    private enum State
    {
        BeforeAct,
        AfterAct
    }
    private List<ILootable> listLootableItem = new();
    private State state;
    private float stateTimer;

    protected void Update()
    {
        if (!isActive) return;
        stateTimer -= Time.deltaTime;
        // switch(state)
        // {
        //     case State.BeforeAct:
        //         break;
        //     case State.AfterAct:
        //         break;
        // }
        if (stateTimer <= 0)
        {
            NextState();
        }
    }

    private void NextState()
    {
        switch (state)
        {
            case State.BeforeAct:
                state = State.AfterAct;
                stateTimer = 1f;
                int totalGoldValue = 0;
                foreach(ILootable lootItem in listLootableItem)
                {
                    lootItem.Loot(character, null);
                    if (lootItem is Gold gold)
                    {
                        totalGoldValue += gold.GoldAmount;
                    }
                }
                OnGoldLooted?.Invoke(totalGoldValue);
                listLootableItem.Clear();
                // OnAnySwordHit?.Invoke(this, EventArgs.Empty);
                break;
            case State.AfterAct:
                CompleteAction();
                break;
        }
    }

    public override string GetActionName(BaseActionData actionData) => $"Loot {actionData.Range}";
    public override string GetActionDesc(BaseActionData actionData) => "";

    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (!character.IsEnemy())
            {
                TakeAction(character.GetGridPosition(), CharacterActionManager.Instance.ExecuteNextAction);
            } 
        });
    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
            !LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition);
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        List<GridPosition> listGridContentInRange = GetLootablePositionInRange();
        foreach(GridPosition position in listGridContentInRange)
        {
            if (LevelGrid.Instance.GetGridContentAtGridPosition(position) is ILootable lootable)
            {
                listLootableItem.Add(lootable);
            }
        }
        OnSelectTarget?.Invoke(listGridContentInRange, 0, false);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        if (listLootableItem.Count == 0) return;
        OnStartActing?.Invoke(this, EventArgs.Empty);
        state = State.BeforeAct;
        stateTimer = 0.5f;
        StartAction(onActionComplete);
    }

    public void ActLooting()
    {
        OnStartActing?.Invoke(this, EventArgs.Empty);
    }

    public override void ResetAction()
    {
        listLootableItem?.Clear();
    }

    public override void TakeActionAI(List<GridPosition> gridPosition, Action onActionComplete)
    {
        throw new NotImplementedException();
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        throw new NotImplementedException();
    }

    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        throw new NotImplementedException();
    }

}