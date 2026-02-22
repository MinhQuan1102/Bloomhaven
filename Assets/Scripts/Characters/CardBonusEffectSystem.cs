using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardBonusEffectSystem : MonoBehaviour
{
    private readonly HashSet<CardBonusEffect> listCardBonusEffect = new();

    public HashSet<CardBonusEffect> GetListCardBonusEffect() => listCardBonusEffect;
    public HashSet<IOnAttackEffect> GetListAttackBonusEffect() => listCardBonusEffect.OfType<IOnAttackEffect>().ToHashSet();
    public HashSet<IOnTakeDamageEffect> GetListBonusDefenseEffect() => listCardBonusEffect.OfType<IOnTakeDamageEffect>().ToHashSet();


    public void AddCardBonus(CardBonusEffect cardBonusEffect)
    {
        listCardBonusEffect.Add(cardBonusEffect);
    }

    public void RemoveCardBonus(CardBonusEffect cardBonusEffect)
    {
        listCardBonusEffect.Remove(cardBonusEffect);
    }
}