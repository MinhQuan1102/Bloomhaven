using System;
using System.Collections.Generic;
using UnityEngine;

public class HealAction : BaseTargetAllyAction
{
    private int healAmount; 

    public override string GetActionName(BaseActionData actionData) => $"Heal {actionData.BuffAction.HealValue}";
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        base.TakeAction(gridPosition, onActionComplete);
        List<GridPosition> listGridPosition = new();
        listGridPosition.Add(gridPosition);
        OnSelectTarget?.Invoke(listGridPosition, healAmount, false);
    }
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        healAmount = actionData.BuffAction.HealValue;
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        ally.Heal(healAmount);
    }

    public void HealLongRest(Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        healAmount = 2;
        listTargetAlly.Add(character);
    }
}