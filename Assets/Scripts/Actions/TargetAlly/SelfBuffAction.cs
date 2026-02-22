using System;
using System.Collections.Generic;
using UnityEngine;

public class SelfBuffAction : BaseTargetAllyAction
{
    protected override int Range => 0;
    public List<CardBonusEffect> listCardBonusEffect = new();
    // public override string GetActionName(BaseActionData actionData) => "Self Buff";
    public override string GetActionDesc(BaseActionData actionData) => actionData.BuffAction.ListCardBonusEffect[0].GetDesc();
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        listCardBonusEffect = actionData.BuffAction.ListCardBonusEffect;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        base.TakeAction(gridPosition, onActionComplete);
        List<GridPosition> listGridPosition = new();
        listGridPosition.Add(gridPosition);
        OnSelectTarget?.Invoke(listGridPosition, 0, false);
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        foreach(CardBonusEffect cardBonusEffect in listCardBonusEffect)
        {
            ally.AddBonusEffect(cardBonusEffect);
        }
    }
}