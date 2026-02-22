using UnityEngine;

public static class Utils
{
    public static IActionEffect GetActionEffectFromEnum(EStatusEffect statusEffect)
    {
        return statusEffect switch
        {
            EStatusEffect.Burned       => new BurnEffect(),
            EStatusEffect.Poisoned     => new PoisonEffect(),
            EStatusEffect.Immobilized  => new ImmobilizeEffect(),
            EStatusEffect.Stunned      => new StunEffect(),
            EStatusEffect.Strengthen   => new StrengthenEffect(),
            EStatusEffect.Weaken       => new WeakenEffect(),
            EStatusEffect.Disarmed     => new DisarmEffect(),
            EStatusEffect.Invisible    => new InvisibleEffect(),
            _ => null
        };
    }
}