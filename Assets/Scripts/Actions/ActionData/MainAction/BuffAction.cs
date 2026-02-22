using System.Collections.Generic;

public class BuffAction
{
    public int HealValue;
    public int ShieldValue;
    public int RetaliateValue;
    public int RetaliateRange = 1;

    public List<CardBonusEffect> ListCardBonusEffect = new();

    public void AddCardBonusEffect(CardBonusEffect cardBonusEffect)
    {
        ListCardBonusEffect.Add(cardBonusEffect);
    }
}