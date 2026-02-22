using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RadiusAttackAction : BaseAttackAction
{
    public override string GetActionDesc(BaseActionData actionData)
    {
        if (actionData.Range == 1)
        {
            return "Target all adjacent enemies";
        }
        else
        {
            return $"Target all enemies within range {actionData.Range}";
        }
    }

    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        DOVirtual.DelayedCall(0.1f, () => {
            TakeAction(character.GetGridPosition(), CharacterActionManager.Instance.ExecuteNextAction);
        });
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        List<GridPosition> targetList = GetValidActionGridPositionList(gridPosition, range);
        foreach(GridPosition targetPosition in targetList)
        {
            BaseCharacter enemy = LevelGrid.Instance.GetCharacterAtGridPosition(targetPosition);
            listTargetEnemy.Add(enemy);  
            bool canSelectMoreTargets = listTargetGridPosition.Count < actionData.TargetCount;
            OnSelectTarget?.Invoke(targetList, CalculateDamage(enemy), canSelectMoreTargets);
        }
        UpdateFocusTargetEnemyVisual(true);
    }

    public override void NextState()
    {
        base.NextState();
    }
}