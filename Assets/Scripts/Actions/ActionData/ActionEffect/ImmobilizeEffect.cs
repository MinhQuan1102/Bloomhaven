public class ImmobilizeEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Immobilized);
    }

    public string GetEffectName()
    {
        return "Immobilize";
    }
}