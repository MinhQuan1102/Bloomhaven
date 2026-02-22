using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

public class HeroActionCardSystem : MonoBehaviour
{
    private readonly HashSet<HeroActionCard> listCard = new();
    private readonly HashSet<HeroActionCard> listAvailableCard = new();
    private readonly HashSet<HeroActionCard> listOnGoingEffectCard = new();
    private readonly HashSet<HeroActionCard> listDiscardedCard = new();
    private readonly HashSet<HeroActionCard> listBurnedCard = new();
    private HeroActionCard currentRandomCard;

    public HashSet<HeroActionCard> GetListActionCard() => listCard;
    public HashSet<HeroActionCard> GetListAvailableActionCard() => listAvailableCard;
    public HashSet<HeroActionCard> GetListOnGoingEffectCard() => listOnGoingEffectCard;
    public HashSet<HeroActionCard> GetListDiscardActionCard() => listDiscardedCard;
    public HashSet<HeroActionCard> GetListBurnedActionCard() => listBurnedCard;

    public HeroActionCard GetRandomDiscardedCard()
    {
        if (listDiscardedCard.Count == 0)
        return null;

        // Nếu chỉ có 1 card
        if (listDiscardedCard.Count == 1)
        {
            currentRandomCard = listDiscardedCard.ElementAt(0);
            return currentRandomCard;
        }

        // Tạo list tạm loại currentRandomCard
        List<HeroActionCard> candidates = listDiscardedCard
            .Where(card => card != currentRandomCard)
            .ToList();

        int index = UnityEngine.Random.Range(0, candidates.Count);
        HeroActionCard card = candidates[index];

        currentRandomCard = card;
        return card;
    }

    public void AddCard(HeroActionCard card)
    {
        listCard.Add(card);
    }

    public void AddAvailableCard(HeroActionCard card)
    {
        listAvailableCard.Add(card);
    }

    public void AddOngoingEffectCard(HeroActionCard card)
    {
        listAvailableCard.Remove(card);
        listDiscardedCard.Remove(card);
        listOnGoingEffectCard.Add(card);
    }

    public void DiscardCard(HeroActionCard card)
    {
        listAvailableCard.Remove(card);
        listOnGoingEffectCard.Remove(card);
        listDiscardedCard.Add(card);
    }

    public void BurnCard(HeroActionCard card)
    {
        listAvailableCard.Remove(card);
        listOnGoingEffectCard.Remove(card);
        listDiscardedCard.Remove(card);
        listBurnedCard.Add(card);
    }

    public void BurnCardRest(HeroActionCard cardToBurn)
    {
        listDiscardedCard.Remove(cardToBurn);
        listBurnedCard.Add(cardToBurn);

        foreach(HeroActionCard card in listDiscardedCard.ToList())
        {
            listAvailableCard.Add(card);
            listDiscardedCard.Remove(card);
        }
    }
}