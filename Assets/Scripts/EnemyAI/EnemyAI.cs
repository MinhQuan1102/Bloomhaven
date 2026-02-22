using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(BaseCharacter))]
public class EnemyAI : MonoBehaviour
{
    private BaseCharacter enemyCharacter;

    private void Awake()
    {
        enemyCharacter = GetComponent<BaseCharacter>();
    }

    public void TakeEnemyAIAction(Action onEnemyAIActionComplete)
    {
        if (enemyCharacter.ContainsEffect(EStatusEffect.Stunned))
        {
            DOVirtual.DelayedCall(0.5f, () => TurnManager.Instance.NextTurn());
            return;
        }
        List<EnemyAIAction> listEnemyAIAction = new();
        List<GridPosition> listGridPosition = new();
        BaseAction action = CharacterActionManager.Instance.GetCurrentActionInQueue();

        if (!action.CanPerformAction(out string message))
        {
            DOVirtual.DelayedCall(0.5f, () => CharacterActionManager.Instance.ExecuteNextAction());
            return;
        }

        if (action.GetBestEnemyAIAction(0) == null)
        {
            DOVirtual.DelayedCall(0.5f, () => CharacterActionManager.Instance.ExecuteNextAction());
            return;
        }

        for (int i = 0; i < action.GetTargetCount(); i++)
        {
            if (action.GetBestEnemyAIAction(i) == null)
                break;
            listEnemyAIAction.Add(action.GetBestEnemyAIAction(i));
        }

        foreach(EnemyAIAction enemyAIAction in listEnemyAIAction)
        {
            listGridPosition.Add(enemyAIAction.gridPosition);
        }
        if (listEnemyAIAction.Count > 0)
        {
            action.TakeActionAI(listGridPosition, onEnemyAIActionComplete);
        }
        else
        {
            CharacterActionManager.Instance.ExecuteNextAction();
        }
    }
}