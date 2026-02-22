public class PoisonEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Poisoned);
    }

    public string GetEffectName()
    {
        return "Poison";
    }
}