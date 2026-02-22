public class StunEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Stunned);
    }

    public string GetEffectName()
    {
        return "Stun";
    }
}