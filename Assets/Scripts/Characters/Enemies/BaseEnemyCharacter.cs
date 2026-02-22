using System;
using UnityEngine;

[RequireComponent(typeof(EnemyActionCardSystem))]
[RequireComponent(typeof(EnemyAI))]
public class BaseEnemyCharacter : BaseCharacter
{
    
    protected EnemyAI enemyAI;
    protected EnemyActionCardSystem actionCardSystem;
    protected EnemyActionCard selectedCard;
    [SerializeField] private bool isEliteEnemy;

    public bool IsEliteEnemy => isEliteEnemy;

    protected override void Awake()
    {
        base.Awake();
        enemyAI = GetComponent<EnemyAI>();
        actionCardSystem = GetComponent<EnemyActionCardSystem>();
    }

    public EnemyActionCard GetSelectedCard() => selectedCard;

    protected override void TurnManager_OnTurnChanged(BaseCharacter currentCharacterTurn, BaseCharacter prevCharacterTurn)
    {
        base.TurnManager_OnTurnChanged(currentCharacterTurn, prevCharacterTurn);
        if (currentCharacterTurn == this)
        {
            if (prevCharacterTurn == null || (prevCharacterTurn != null && currentCharacterTurn.GetName() != prevCharacterTurn.GetName()))
            {
                if (IsAlive())
                {
                    UIInGameManager.Instance.SetActiveGameMessage(true, $"{GetName()}'s Turn");
                }
            }
            
            CharacterActionManager.Instance.ExecuteNextAction(); 
            // enemyAI.TakeEnemyAIAction(CharacterActionManager.Instance.ExecuteNextAction);
        }

    }

    protected override void TurnManager_OnRoundChanged(object sender, int e)
    {
        base.TurnManager_OnRoundChanged(sender, e);
        selectedCard = null;
        shieldSystem.GainShield(GetCharacterSO().GetEnemyStats(GetLevel()).BaseShieldValue);
        shieldSystem.GainRetaliate(GetCharacterSO().GetEnemyStats(GetLevel()).BaseRetaliateValue, GetCharacterSO().GetEnemyStats(GetLevel()).BaseRetaliateRange);
    }

    public EnemyActionCard GetRandomCard()
    {
        return actionCardSystem.GetRandomCard();
    }

    public EnemyActionCard GetCardByName(string name)
    {
        return actionCardSystem.GetCardByName(name);
    }

    public void SetupAction(EnemyActionCard actionCard)
    {
        
        foreach(BaseActionData action in actionCard.GetListCardAction())
        {
            EnqueueAction(action);
        }
        SetInitiativeValue(actionCard.InitiativeValue);
        selectedCard = actionCard;
        
    }
}