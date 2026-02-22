public interface IOnTakeDamageEffect
{
    int GetMitigatedDamage();
    bool HasRemainingUse();
    bool IsAppliedThisRoundOnly();
    void Consume();
}