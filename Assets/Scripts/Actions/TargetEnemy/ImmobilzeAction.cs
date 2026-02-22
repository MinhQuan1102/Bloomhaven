using System;
using System.Collections.Generic;
using UnityEngine;

public class ImmobilizeAction : BaseTargetEnemyAction
{

    public override string GetActionName(BaseActionData actionData) => "Immobilze";
    public override string GetActionDesc(BaseActionData actionData)
    {
        if (actionData.DebuffAction.IsRadius)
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
        else
        {
            if (actionData.Range == 1)
            {
                return "Target 1 adjacent enemy";
            }
            else
            {
                return $"Target 1 enemy within range {actionData.Range}";
            }
        }
    }
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        base.TakeAction(gridPosition, onActionComplete);
        // List<GridPosition> listGridPosition = new();
        // listGridPosition.Add(gridPosition);
        // OnSelectTarget?.Invoke(listGridPosition, healAmount, false);
    }
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
    }

    public override void ExecuteAction(BaseCharacter enemy)
    {
        enemy.ApplyEffect(EStatusEffect.Immobilized);
    }
}