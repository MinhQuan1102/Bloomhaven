using System.Collections.Generic;

public class CardBonusAttack : CardBonusEffect, IOnAttackEffect
{
    public int AttackBonus = 0;
    public bool IsDoubleAttackValue = false;

    public override string GetDesc()
    {
        if (AttackBonus > 0)
        {
            if (IsAppliedThisRoundOnly)
            {
                return $"Add +{AttackBonus} Attack to all your attacks this round";
            }
            else if (RemainingCount > 0)
            {
                return $"On the next {RemainingCount} attacks, gain Attack +{RemainingCount}";
            }
        } 
        else if (IsDoubleAttackValue)
        {
            if (IsAppliedThisRoundOnly)
            {
                return "On the your next attack this round, double the value of the attack";
            } 
            else if (RemainingCount > 0)
            {
                return $"On the your next {RemainingCount} attack, double the value of the attack";
            }
        }
        return "";
    }

    public int GetBonusDamage() => AttackBonus;
    public bool HasRemainingUse() => RemainingCount > 0;
    public override bool CanApply(ActionContext actionContext) => true;
    bool IOnAttackEffect.CanApply(ActionContext actionContext) => CanApply(actionContext);

    void IOnAttackEffect.Consume()
    {
        Consume();
    }

    bool IOnAttackEffect.IsAppliedThisRoundOnly() => IsAppliedThisRoundOnly;

    bool IOnAttackEffect.IsDoubleAttackValue() => IsDoubleAttackValue;

    public List<IActionEffect> GetListActionEffect() => new();
}