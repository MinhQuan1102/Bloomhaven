using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TurnManager : Singleton<TurnManager>
{
    public delegate void TurnChangedHandler(BaseCharacter current, BaseCharacter prev);
    public event TurnChangedHandler OnTurnChanged;
    public event EventHandler<int> OnRoundChanged;
    private Queue<BaseCharacter> turnQueue = new();
    private int round = 0;
    private BaseCharacter currentCharacterTurn;
    private BaseCharacter prevCharacterTurn;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        if (turnQueue.Count == 0) return;
        // currentCharacterTurn = CharacterManager.Instance.GetListCharacters()[0];
    }

    public Queue<BaseCharacter> GetTurnQueue() => turnQueue;
    public int GetRound() => round;
    public BaseCharacter GetCurrentCharacterTurn() => currentCharacterTurn;
    public bool IsEnemyTurn() => GetCurrentCharacterTurn() != null && GetCurrentCharacterTurn().IsEnemy();
    private BaseCharacter GetPreviousTurnCharacter() => prevCharacterTurn;

    public void NextTurn()
    {
        Debug.Log("NEXT TURN");
        CharacterActionManager.Instance.SetSelectedAction(null);

        if (currentCharacterTurn != null)
        {
            prevCharacterTurn = currentCharacterTurn;
        }
        if (turnQueue.Count == 0)
        {
            round++;
            OnRoundChanged?.Invoke(this, round);
            currentCharacterTurn = null;
        }
        else
        {
            currentCharacterTurn = turnQueue.Dequeue();
            if (!currentCharacterTurn.IsAlive())
            {
                Debug.Log("NEXT TURN: NULL");
                OnTurnChanged?.Invoke(currentCharacterTurn, GetPreviousTurnCharacter());
                return;
            }
            if (currentCharacterTurn is BaseHeroCharacter baseHeroCharacter)
            {
                UIInGameManager.Instance.SetInfoActionCardsForHero(baseHeroCharacter);
            }
            
        }
        OnTurnChanged?.Invoke(currentCharacterTurn, GetPreviousTurnCharacter());
        // currentCharacterTurn = CharacterManager.Instance.GetListCharacters()[turnIndex];
    }

}
