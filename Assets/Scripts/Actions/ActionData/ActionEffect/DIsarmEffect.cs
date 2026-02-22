public class DisarmEffect : IActionEffect
{
    public void Apply(BaseCharacter target)
    {
        target.ApplyEffect(EStatusEffect.Disarmed);
    }

    public string GetEffectName()
    {
        return "Disarm";
    }
}