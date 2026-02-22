public class InvisibleEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Invisible);
    }

    public string GetEffectName()
    {
        return "Immobilize";
    }
}