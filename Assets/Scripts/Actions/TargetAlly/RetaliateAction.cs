using System;
using System.Collections.Generic;
using UnityEngine;

public class RetaliateAction : BaseTargetAllyAction
{
    private int retaliateValue; 
    private int retaliateRange; 

    public override string GetActionName(BaseActionData actionData) => $"Retaliate {actionData.BuffAction.RetaliateValue}";
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        retaliateValue = actionData.BuffAction.RetaliateValue;
        retaliateRange = actionData.BuffAction.RetaliateRange;
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        ally.GainRetaliate(retaliateValue, retaliateRange);
    }
}