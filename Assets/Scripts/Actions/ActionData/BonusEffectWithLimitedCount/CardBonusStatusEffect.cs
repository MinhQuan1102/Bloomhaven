using System.Collections.Generic;

public class CardBonusStatusEffect : CardBonusEffect, IOnAttackEffect, IEffectContainer
{
    private List<IActionEffect> listActionEffect = new();

    public override string GetDesc()
    {
        return $"Add {GetConditionDesc()} to all of your attacks";
    }

    public string GetConditionDesc()
    {
        string text = "";
        
        foreach(IActionEffect actionEffect in listActionEffect)
        {
            text += actionEffect.GetEffectName() + ", ";
        }
        return text[..^2];
    }

    public bool HasRemainingUse() => RemainingCount > 0;
    public override bool CanApply(ActionContext actionContext) => true;
    bool IOnAttackEffect.CanApply(ActionContext actionContext) => CanApply(actionContext);

    void IOnAttackEffect.Consume()
    {
        Consume();
    }

    bool IOnAttackEffect.IsAppliedThisRoundOnly() => IsAppliedThisRoundOnly;

    public int GetBonusDamage()
    {
        return 0;
    }

    public bool IsDoubleAttackValue()
    {
        return false;
    }

    public List<IActionEffect> GetListActionEffect() => listActionEffect;

    public void AddEffect(IActionEffect actionEffect)
    {
        listActionEffect.Add(actionEffect);
    }

    public bool HasEffect<T>() where T : IActionEffect
    {
        throw new System.NotImplementedException();
    }
}