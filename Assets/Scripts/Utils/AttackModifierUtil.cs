public static class AttackModifierUtils
{
    public static int Compare(
        AttackModifierCard a,
        AttackModifierCard b,
        int baseValue)
    {
        int valueA = a.GetModifiedAttackValue(baseValue);
        int valueB = b.GetModifiedAttackValue(baseValue);

        return valueA.CompareTo(valueB);
        // > 0 : a > b
        // = 0 : a == b
        // < 0 : a < b
    }
}