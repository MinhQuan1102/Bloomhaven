using System;
using System.Collections.Generic;
using UnityEngine;

public class ShieldAction : BaseTargetAllyAction
{
    private int shieldAmount; 

    public override string GetActionName(BaseActionData actionData) => $"Shield {actionData.BuffAction.ShieldValue}";
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        shieldAmount = actionData.BuffAction.ShieldValue;
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        ally.GainShield(shieldAmount);
    }
}