using System;
using System.Collections.Generic;
using UnityEngine;

public class AOEAttackAction : BaseAttackAction
{
    [SerializeField] private int type = 1;

    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        type = actionData.AttackAction.AOEAttackType;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        if (!IsGridPositionValidToTakeAction(gridPosition))
        {
            return;
        }
        List<GridPosition> targetList = new();
    
        GridPosition attackerPos = character.GetGridPosition();
        GridPosition targetPos = gridPosition;
        targetList.Add(targetPos);
        GridPosition offset = targetPos - attackerPos;

        bool isOddRow = attackerPos.z % 2 == 1;
        GridPosition[] listNeighborGridPosition = isOddRow ? HexDirectionsOdd : HexDirectionsEven;
        int directionIndex = GetDirectionIndex(offset, isOddRow);
        List<GridPosition> listAOEGridPosition = new();

        // Lấy ra các neighbor grid position theo pattern
        switch(type)
        {
            case 1:
            {
                int nextIndex = (directionIndex + 1) % 6;
                GridPosition nextDirection = attackerPos + listNeighborGridPosition[nextIndex];
                listAOEGridPosition.Add(nextDirection);
                break;   
            }
            case 2:
            {
                int nextIndex = (directionIndex + 1) % 6;
                int prevIndex = (directionIndex - 1) % 6;
                GridPosition nextDirection = attackerPos + listNeighborGridPosition[nextIndex];
                GridPosition prevDirection = attackerPos + listNeighborGridPosition[prevIndex];
                listAOEGridPosition.Add(nextDirection);
                listAOEGridPosition.Add(prevDirection);
                break;
                    
            }
        }

        foreach(GridPosition position in listAOEGridPosition)
        {
            if (LevelGrid.Instance.IsValidGridPosition(position))
            {
                var enemy = LevelGrid.Instance.GetCharacterAtGridPosition(position);
                if (enemy != null)
                {
                    targetList.Add(position);
                }
            }
        }

        foreach(GridPosition targetPosition in targetList)
        {
            BaseCharacter enemy = LevelGrid.Instance.GetCharacterAtGridPosition(targetPosition);
            listTargetEnemy.Add(enemy);  
            bool canSelectMoreTargets = listTargetGridPosition.Count < actionData.TargetCount;
            OnSelectTarget?.Invoke(targetList, CalculateDamage(enemy), canSelectMoreTargets);
        }
        UpdateFocusTargetEnemyVisual(true);
        
    }
}