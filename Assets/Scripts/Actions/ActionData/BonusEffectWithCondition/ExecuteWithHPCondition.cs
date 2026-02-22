using System.Collections.Generic;

public class ExecuteWithHPCondition : IBonusWithCondition
{
    public int hpCondition;
    public bool CanApply(ActionContext context)
    {
        BaseCharacter target = context.Targets;
        return target.GetHealth() <= hpCondition;
    }

    public void Apply(ActionContext context)
    {
        context.IsInstantKill = true;
    }

    public string GetCardDesc()
    {
        string text = $"Kill one adjacent enemy whose health point is less or equal to {hpCondition}";
        return text;
    }

    public bool IsOptional() => false;
}