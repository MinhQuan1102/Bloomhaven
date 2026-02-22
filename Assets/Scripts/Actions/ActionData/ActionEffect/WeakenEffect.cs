public class WeakenEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Weaken);
    }

    public string GetEffectName()
    {
        return "Weaken";
    }
}