using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;
public class EnemyActionCardSystem : MonoBehaviour
{
    private readonly List<EnemyActionCard> listActionCard = new();

    public void ShuffleCards()
    {
        Random random = new();

        int n = listActionCard.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);

            (listActionCard[n], listActionCard[k]) = (listActionCard[k], listActionCard[n]);
        }
    }

    public EnemyActionCard GetRandomCard()
    {
        if (listActionCard.Count == 0)
            return default;

        int index = UnityEngine.Random.Range(0, listActionCard.Count);
        EnemyActionCard card = listActionCard[index];
        return card;
    }

    public EnemyActionCard GetCardByName(string name)
    {
        EnemyActionCard card = listActionCard.Find((card) => card.GetName() == name);
        if (!card.IsReuseable)
        {
            RemoveCard(card);
        }
        return card;
    }

    public void AddCard(EnemyActionCard card)
    {
        listActionCard.Add(card);
    }

    public void RemoveCard(EnemyActionCard card)
    {
        listActionCard.Remove(card);
    }
}