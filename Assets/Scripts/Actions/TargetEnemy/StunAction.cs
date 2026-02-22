using System;
using System.Collections.Generic;
using UnityEngine;

public class StunAction : BaseTargetEnemyAction
{

    public override string GetActionName(BaseActionData actionData) => "Stun";
   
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
        enemy.ApplyEffect(EStatusEffect.Stunned);
    }
}