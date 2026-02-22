using System;
using System.Collections.Generic;
using UnityEngine;

public class StraightLineAttackAction : BaseAttackAction
{
    [SerializeField] private int straightLineRange = 2;

    public override void Setup(BaseActionData actionData)
    {
        base.Setup(actionData);
        straightLineRange = actionData.AttackAction.LineAttackRange;
    }
    
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        if (!IsGridPositionValidToTakeAction(gridPosition))
            return;

        // 1) Tìm hướng
        int dirIndex = GetDirectionIndex(character.GetGridPosition(), gridPosition);
        if (dirIndex == -1)
        {
            return;
        }

        // 2) Lấy toàn bộ ô thẳng hàng
        List<GridPosition> targets = new()
        {
            gridPosition // target đầu tiên
        };

        var straightPositions = GetStraightLine(gridPosition, dirIndex, straightLineRange - 1);
        targets.AddRange(straightPositions);

        // 3) Lấy enemy
        foreach (GridPosition pos in targets)
        {
            BaseCharacter enemy = LevelGrid.Instance.GetCharacterAtGridPosition(pos);
            if (enemy != null)
                listTargetEnemy.Add(enemy);
            bool canSelectMoreTargets = listTargetGridPosition.Count < actionData.TargetCount;
            OnSelectTarget?.Invoke(targets, CalculateDamage(enemy), canSelectMoreTargets);
        }
        UpdateFocusTargetEnemyVisual(true);
        
    }

  
}