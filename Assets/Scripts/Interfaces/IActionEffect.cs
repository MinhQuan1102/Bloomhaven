public interface IActionEffect
{
    string GetEffectName();
    void Apply(BaseCharacter target);
}