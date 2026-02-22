public class BruteActionData : BaseActionData
{
    public BruteActionData(BaseAction baseAction) : base(baseAction)
    {
        
    }

    public bool IsBuffAttackThisTurn;
    public int BuffAttackDamageThisTurn;

    public bool IsGainShieldOnTakenDamage;
    public int ShieldValueOnTakenDamage;
    public int ShieldCountOnTakenDamage;
}