using System.Collections.Generic;

public class ExecuteWithStatusEffectCondition : IBonusWithCondition, IStatusEffectContainer
{
    public List<EStatusEffect> ListEffectCondition = new();

    public bool CanApply(ActionContext context)
    {
        GridPosition targetPosition = context.Targets.GetGridPosition();
        BaseCharacter target = LevelGrid.Instance.GetCharacterAtGridPosition(targetPosition);
        if (target != null)
        {
            foreach(EStatusEffect actionEffect in ListEffectCondition)
            {
                if (!target.ContainsEffect(actionEffect)) return false;
            }
            return true;
        }
        return false;
    }

    public void Apply(ActionContext context)
    {
        context.IsInstantKill = true;
    }

    public string GetCardDesc()
    {
        string text = "Kill one adjacent enemy with ";
        
        foreach(EStatusEffect actionEffect in ListEffectCondition)
        {
            text += actionEffect + " ";
        }
        return text;
    }

    public bool IsOptional() => false;

    public void AddEffect(EStatusEffect actionEffect)
    {
        ListEffectCondition.Add(actionEffect);
    }

    public bool HasEffect(EStatusEffect actionEffect)
    {
        return ListEffectCondition.Contains(actionEffect);
    }
}