using System.Collections.Generic;

public class AttackAction
{
    public int Damage = 2;
    public bool IsLineAttack;
    public int LineAttackRange;
    public bool IsAOEAttack;
    public int AOEAttackType;
    public bool IsPush;
    public int PushRange;
    public bool IsPull;
    public int PullRange;
    public bool IsPierce;
    public int PierceValue;
    public bool IsInstantKill;
    public List<IBonusWithCondition> ListBonusWithCondition = new();

    public void AddBonusWithCondition(IBonusWithCondition bonusWithCondition)
    {
        ListBonusWithCondition.Add(bonusWithCondition);
    }
}