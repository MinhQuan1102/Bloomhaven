using System.Collections.Generic;

public class BonusAttackIfAllyNearTargetEffect : IBonusWithCondition, IEffectContainer
{
    public int BonusAttack;
    public List<IActionEffect> ListEffect = new();

    public bool CanApply(ActionContext context)
    {
        GridPosition targetPosition = context.Targets.GetGridPosition();
        return LevelGrid.Instance.HasAnyAllyOnNeighborGridPositions(targetPosition, context.Caster);
    }

    public void Apply(ActionContext context)
    {
        context.AttackModifier += BonusAttack;
        context.ListActionEffect = ListEffect;
    }

    public string GetCardDesc()
    {
        string text = "Add ";
        if (BonusAttack > 0)
        {
            text += $"+{BonusAttack} Attack ";
        }
        foreach(IActionEffect actionEffect in ListEffect)
        {
            text += actionEffect.GetEffectName() + " ";
        }
        text += "when the target is adjacent to any of your allies.";
        return text;
    }

    public bool IsOptional() => true;

    public void AddEffect(IActionEffect actionEffect)
    {
        ListEffect.Add(actionEffect);
    }

    public bool HasEffect<T>() where T : IActionEffect
    {
        foreach (var effect in ListEffect)
        {
            if (effect is T)
                return true;
        }
        return false;
    }
}