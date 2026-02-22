using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public class AttackModifierSystem : MonoBehaviour
{
    private List<AttackModifierCard> listAttackModifier = new();

    private void Awake()
    {
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Double, true));
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Zero, true));
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Plus1, true));
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Plus2, false));
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Plus0, true));
        listAttackModifier.Add(new AttackModifierCard(EAttackModifier.Minus2, false));
    }

    public int GetModifiedAttackValue(int damage, out List<AttackModifierCard> listAttackModifierCard, bool hasStrengthen = false, bool hasWeaken = false)
    {
        int modifiedAttackValue;
        if (hasStrengthen || hasWeaken)
        {
            AttackModifierCard card1 = GetRandomCard();
            AttackModifierCard card2 = GetRandomCard();

            int value1 = card1.GetModifiedAttackValue(damage);
            int value2 = card2.GetModifiedAttackValue(damage);

            modifiedAttackValue = hasStrengthen
                ? Mathf.Max(value1, value2)
                : Mathf.Min(value1, value2);
            listAttackModifierCard = new List<AttackModifierCard> { card1, card2 };
        }
        else
        {
            AttackModifierCard attacKModifierCard = GetRandomCard();
            modifiedAttackValue = attacKModifierCard.GetModifiedAttackValue(damage);
            listAttackModifierCard = new List<AttackModifierCard> { attacKModifierCard };
        }
        return modifiedAttackValue;
    }

    public void ShuffleCards()
    {
        Random random = new();

        int n = listAttackModifier.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);

            (listAttackModifier[n], listAttackModifier[k]) = (listAttackModifier[k], listAttackModifier[n]);
        }
    }

    public AttackModifierCard GetRandomCard()
    {
        if (listAttackModifier.Count == 0)
            return default;

        int index = UnityEngine.Random.Range(0, listAttackModifier.Count);
        AttackModifierCard card = listAttackModifier[index];
        if (!card.isReusable)
        {
            RemoveCard(card);
        }
        return card;
    }

    public void AddCard(AttackModifierCard card)
    {
        listAttackModifier.Add(card);
    }

    public void RemoveCard(AttackModifierCard card)
    {
        listAttackModifier.Remove(card);
    }
}