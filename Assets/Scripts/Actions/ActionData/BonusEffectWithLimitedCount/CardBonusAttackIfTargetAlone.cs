using System.Collections.Generic;

public class CardBonusAttackIfTargetAlone : CardBonusEffect, IOnAttackEffect
{
    public int AttackBonus = 0;
    public bool IsDoubleAttackValue = false;

    public override string GetDesc()
    {
        if (AttackBonus > 0)
        {
            if (IsAppliedThisRoundOnly)
            {
                return $"Add +{AttackBonus} Attack to all your attacks this round targeting enemies adjacent to none of their allies";
            }
            else if (RemainingCount > 0)
            {
                return $"On the next {RemainingCount} attacks targeting enemies adjacent to none of their allies, gain Attack +{RemainingCount}";
            }
        } 
        else if (IsDoubleAttackValue)
        {
            if (IsAppliedThisRoundOnly)
            {
                return $"On the your next attack targeting enemies adjacent to none of their allies this round, double the value of the attack";
            } 
            else if (RemainingCount > 0)
            {
                return $"On the your next {RemainingCount} attack targeting enemies adjacent to none of their allies, double the value of the attack";
            }
        }
        return "";
    }

    public int GetBonusDamage() => AttackBonus;
    public bool HasRemainingUse() => RemainingCount > 0;
    public override bool CanApply(ActionContext context)
    {
        GridPosition targetPosition = context.Targets.GetGridPosition();
        return !LevelGrid.Instance.HasAnyAllyOnNeighborGridPositions(targetPosition, context.Targets);
    }

    void IOnAttackEffect.Consume()
    {
        Consume();
    }

    bool IOnAttackEffect.IsAppliedThisRoundOnly() => IsAppliedThisRoundOnly;

    bool IOnAttackEffect.IsDoubleAttackValue() => IsDoubleAttackValue;
    bool IOnAttackEffect.CanApply(ActionContext actionContext) => CanApply(actionContext);

    public List<IActionEffect> GetListActionEffect() => new();

}