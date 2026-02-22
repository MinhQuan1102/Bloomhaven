using System;

public struct AttackModifierCard
{
    public EAttackModifier type;
    public bool isReusable;

    public AttackModifierCard(EAttackModifier type, bool isReusable)
    {
        this.type = type;
        this.isReusable = isReusable;
    }

    public readonly string GetDisplayValue()
    {
        string displayValue = type switch
        {
            EAttackModifier.Double => "x2",
            EAttackModifier.Plus2 => "+2",
            EAttackModifier.Plus1 => "+1",
            EAttackModifier.Plus0 => "+0",
            EAttackModifier.Minus1 => "-1",
            EAttackModifier.Minus2 => "-2",
            EAttackModifier.Zero => "x0",
            _ => ""
        };
        return displayValue;
    }

    public int GetModifiedAttackValue(int baseValue)
    {
        int modifiedAttackValue = type switch
        {
            EAttackModifier.Double => baseValue * 2,
            EAttackModifier.Plus2 => baseValue + 2,
            EAttackModifier.Plus1 => baseValue + 1,
            EAttackModifier.Plus0 => baseValue,
            EAttackModifier.Minus1 => baseValue - 1,
            EAttackModifier.Minus2 => baseValue -2,
            EAttackModifier.Zero => 0,
            _ => baseValue
        };
        return modifiedAttackValue;
    }

}