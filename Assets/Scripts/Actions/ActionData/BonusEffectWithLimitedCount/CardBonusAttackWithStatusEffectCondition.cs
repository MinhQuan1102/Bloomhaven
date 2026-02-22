using System.Collections.Generic;

public class CardBonusAttackWithStatusEffectCondition : CardBonusEffect, IOnAttackEffect, IStatusEffectContainer
{
    public int AttackBonus = 0;
    public bool IsDoubleAttackValue = false;
    private List<EStatusEffect> listConditionEffect = new();

    public override string GetDesc()
    {
        if (AttackBonus > 0)
        {
            if (IsAppliedThisRoundOnly)
            {
                return $"Add +{AttackBonus} Attack to all your attacks targeting enemies with {GetConditionDesc()} this round";
            }
            else if (IsOnGoingEffect)
            {
                return $"Add +{AttackBonus} Attack to all your attacks targeting enemies with {GetConditionDesc()}";
            }
            else if (RemainingCount > 0)
            {
                return $"On the next {RemainingCount} attacks targeting enemies with {GetConditionDesc()}, gain Attack +{AttackBonus}";
            }
        } 
        else if (IsDoubleAttackValue)
        {
            if (IsAppliedThisRoundOnly)
            {
                return $"On the your next attack targeting enemies with {GetConditionDesc()} this round, double the value of the attack";
            } 
            else if (RemainingCount > 0)
            {
                return $"On the your next {RemainingCount} attack targeting enemies with {GetConditionDesc()}, double the value of the attack";
            }
        }
        return "";
    }

    public string GetConditionDesc()
    {
        string text = "";
        
        foreach(EStatusEffect actionEffect in listConditionEffect)
        {
            text += actionEffect + ", ";
        }
        return text[..^2];
    }

    public int GetBonusDamage() => AttackBonus;
    public bool HasRemainingUse() => RemainingCount > 0;
    public override bool CanApply(ActionContext actionContext)
    {
        BaseCharacter target = actionContext.Targets;
        if (target != null)
        {
            foreach(EStatusEffect actionEffect in listConditionEffect)
            {
                if (target.ContainsEffect(actionEffect)) return true;
            }
            return false;
        }
        return false;
    }

    void IOnAttackEffect.Consume()
    {
        Consume();
    }

    bool IOnAttackEffect.IsAppliedThisRoundOnly() => IsAppliedThisRoundOnly;

    bool IOnAttackEffect.IsDoubleAttackValue() => IsDoubleAttackValue;
    bool IOnAttackEffect.CanApply(ActionContext actionContext) => CanApply(actionContext);

    public void AddEffect(EStatusEffect actionEffect)
    {
        listConditionEffect.Add(actionEffect);
    }

    public bool HasEffect(EStatusEffect actionEffect)
    {
        throw new System.NotImplementedException();
    }

    public List<IActionEffect> GetListActionEffect() => new();

}