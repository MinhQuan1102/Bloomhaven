using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HeroActionCardSystem))]
public class BaseHeroCharacter : BaseCharacter
{
    public static event EventHandler<int> OnBeforeDamageTaken;
    public event Action OnCardBurnedToNegateDamage;
    protected HeroActionCardSystem actionCardSystem;

    protected override void Awake()
    {
        base.Awake();
        actionCardSystem = GetComponent<HeroActionCardSystem>();
    }

    public HashSet<HeroActionCard> GetListActionCard() => actionCardSystem.GetListActionCard();
    public HashSet<HeroActionCard> GetListAvailableActionCard() => actionCardSystem.GetListAvailableActionCard();
    public HashSet<HeroActionCard> GetListOnGoingEffectCard() => actionCardSystem.GetListOnGoingEffectCard();
    public HashSet<HeroActionCard> GetListDiscardActionCard() => actionCardSystem.GetListDiscardActionCard();
    public HashSet<HeroActionCard> GetListBurnedActionCard() => actionCardSystem.GetListBurnedActionCard();
    public bool CanPerformRest() => actionCardSystem.GetListDiscardActionCard().Count > 0;
    public bool CanPerformRedraw() => healthSystem.GetHealth() > 1;
    public bool CanPerformBurn1AvaiableCard() => GetListAvailableActionCard().Count >= 1;
    public bool CanPerformBurn2DiscardedCards() => GetListDiscardActionCard().Count >= 2;
    public HeroActionCard GetRandomDiscardedCard() => actionCardSystem.GetRandomDiscardedCard();
    public void AddAvailableCard(HeroActionCard card) => actionCardSystem.AddAvailableCard(card);
    public void AddOngoingEffectCard(HeroActionCard card) => actionCardSystem.AddOngoingEffectCard(card);
    public void DiscardCard(HeroActionCard card) => actionCardSystem.DiscardCard(card);
    public void BurnCard(HeroActionCard card) => actionCardSystem.BurnCard(card);
    public void BurnCardRest()
    {
        foreach(HeroActionCard cardToBurn in CardSelectionManager.Instance.GetListCardToBurn())
        {
            actionCardSystem.BurnCardRest(cardToBurn);
        }
        CheckExhausted();
    }

    public void BurnCardToNegateDamage()
    {
        OnCardBurnedToNegateDamage?.Invoke();
    }

    public override void BeforeTakeDamage(EDamageType damageType, int damage)
    {
        base.BeforeTakeDamage(damageType, damage);
        OnBeforeDamageTaken?.Invoke(this, damage);
    }

    public bool CheckExhausted()
    {
        if (GetListAvailableActionCard().Count < 2 && GetListDiscardActionCard().Count < 2)
        {
            healthSystem.Die();
            UIInGameManager.Instance.SetActiveGameMessage(true, $"{GetName()} is exhausted");
            return true;
        }
        return false;
    }

    protected override void TurnManager_OnTurnChanged(BaseCharacter currentCharacterTurn, BaseCharacter prevCharacterTurn)
    {
        base.TurnManager_OnTurnChanged(currentCharacterTurn, prevCharacterTurn);
        if (prevCharacterTurn == this)
        {
            CheckExhausted();
        }

        if (currentCharacterTurn == this)
        {
            if (IsAlive())
            {
                UIInGameManager.Instance.SetActiveGameMessage(true, $"{GetName()}'s Turn"); 
            }
            else
            {
                CharacterActionManager.Instance.ExecuteNextAction(); 
            }
        }
    }
}
