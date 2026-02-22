using System;
using System.Collections.Generic;
using UnityEngine;

public class InvisibleAction : BaseTargetAllyAction
{
    public override string GetActionName(BaseActionData actionData) => "Invisible";
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        base.TakeAction(gridPosition, onActionComplete);
        List<GridPosition> listGridPosition = new();
        listGridPosition.Add(gridPosition);
        OnSelectTarget?.Invoke(listGridPosition, 0, false);
    }
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        ally.ApplyEffect(EStatusEffect.Invisible);
    }
}