public class StrengthenEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Strengthen);
    }

    public string GetEffectName()
    {
        return "Strengthen";
    }
}