public class CardBonusDefense : CardBonusEffect, IOnTakeDamageEffect
{
    public int MitigatedDamage;
    public bool IsNegateAllDamage;
    public override string GetDesc() 
    {
        if (MitigatedDamage > 0 && RemainingCount > 0)
        {
            return $"On the next {RemainingCount} sources of damage from attacks targeting you, gain Shield {MitigatedDamage}";
        } 
        else if (IsNegateAllDamage)
        {
            if (IsAppliedThisRoundOnly)
            {
                return "The next time you suffer damage this round, suffer no damage instead";
            } 
            else if (RemainingCount > 0)
            {
                return $"On the next {RemainingCount} sources of damage from attacks targeting you, suffer no damage instead";
            }
        }
        return "";
    }

    public int GetMitigatedDamage() => MitigatedDamage;

    public bool HasRemainingUse() => RemainingCount > 0;

    public override bool CanApply(ActionContext actionContext) => true;

    void IOnTakeDamageEffect.Consume()
    {
        Consume();
    }

    bool IOnTakeDamageEffect.IsAppliedThisRoundOnly() => IsAppliedThisRoundOnly;
}