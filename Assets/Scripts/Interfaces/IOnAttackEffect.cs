using System.Collections.Generic;

public interface IOnAttackEffect
{
    int GetBonusDamage();
    bool IsDoubleAttackValue();
    List<IActionEffect> GetListActionEffect();
    bool HasRemainingUse();
    bool IsAppliedThisRoundOnly();
    void Consume();
    bool CanApply(ActionContext actionContext);
}