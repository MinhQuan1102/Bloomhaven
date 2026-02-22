using System;
using System.Collections.Generic;
using UnityEngine;

public class StrengthenAction : BaseTargetAllyAction
{
    public override string GetActionName(BaseActionData baseActionData) => "Strengthen";
    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
    }

    public override void ExecuteAction(BaseCharacter ally)
    {
        ally.ApplyEffect(EStatusEffect.Strengthen);
    }
}