public class BurnEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Burned);
    }

    public string GetEffectName()
    {
        return "Burn";
    }
}