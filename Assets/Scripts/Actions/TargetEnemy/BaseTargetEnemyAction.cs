using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BaseTargetEnemyAction : BaseAction
{
    public event EventHandler OnStartActing;
    public event EventHandler OnStopActing;
    private enum State
    {
        BeforeAct,
        AfterAct
    }
    protected List<BaseCharacter> listTargetEnemy = new();
    private const float ROTATE_SPEED = 20f;
    private State state;
    private float stateTimer;
    private bool isRadiusRange;

    protected void Update()
    {
        if (!isActive) return;
        stateTimer -= Time.deltaTime;
        switch(state)
        {
            case State.BeforeAct:
                Vector3 aimDirection = (listTargetEnemy[0].GetWorldPosition() - character.GetWorldPosition()).normalized;
                transform.forward = Vector3.Lerp(transform.forward, aimDirection, ROTATE_SPEED * Time.deltaTime);
                break;
            case State.AfterAct:
                break;
        }
        if (stateTimer <= 0)
        {
            NextState();
        }
    }

    private void NextState()
    {
        switch (state)
        {
            case State.BeforeAct:
                state = State.AfterAct;
                stateTimer = 2f;
                foreach(BaseCharacter enemy in listTargetEnemy)
                {
                    ExecuteAction(enemy);
                }
                listTargetEnemy.Clear();
                // OnAnySwordHit?.Invoke(this, EventArgs.Empty);
                break;
            case State.AfterAct:
                UpdateFocusTargetEnemyVisual(false);
                OnStopActing?.Invoke(this, EventArgs.Empty);
                CompleteAction();
                break;
        }
    }

    public override string GetActionName(BaseActionData actionData) => "Base Target Enemy";
    public override string GetActionDesc(BaseActionData actionData)
    {
        if (actionData.DebuffAction.IsRadius)
        {
            if (actionData.Range == 1)
            {
                return "Target all adjacent enemies";
            }
            else
            {
                return $"Target all enemies within range {actionData.Range}";
            }
        }
        else
        {
            if (actionData.Range == 1)
            {
                return "Target 1 adjacent enemy";
            }
            else
            {
                return $"Target 1 enemy within range {actionData.Range}";
            }
        }
    }
    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        isRadiusRange = actionData.DebuffAction.IsRadius;
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (!character.IsEnemy() && isRadiusRange)
            {
                AutoTakeAction(character.GetGridPosition(), CharacterActionManager.Instance.ExecuteNextAction);
            } 
        });
    }

    public virtual void ExecuteAction(BaseCharacter ally)
    {
        
    }

    public override void ResetAction()
    {
        UpdateFocusTargetEnemyVisual(false);
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        if (!IsGridPositionValidToTakeAction(gridPosition))
        {
            return;
        }
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        List<GridPosition> listGridPosition = new();
        foreach(GridPosition neighborGridPosition in LevelGrid.Instance.GetListNeighborGridPosition(gridPosition))
        {
            if (!LevelGrid.Instance.IsValidGridPosition(neighborGridPosition)) continue;
            if (LevelGrid.Instance.HasAnyEnemyOnGridPosition(neighborGridPosition, character.IsEnemy()))
            {
                listGridPosition.Add(neighborGridPosition);
                listTargetEnemy.Add(LevelGrid.Instance.GetCharacterAtGridPosition(neighborGridPosition));
            }
        }        
        UpdateFocusTargetEnemyVisual(true);
        OnSelectTarget?.Invoke(listGridPosition, 0, false);
    }

    protected void AutoTakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        List<GridPosition> listGridPosition = new();
        foreach(GridPosition neighborGridPosition in LevelGrid.Instance.GetListNeighborGridPosition(gridPosition))
        {
            if (!LevelGrid.Instance.IsValidGridPosition(neighborGridPosition)) continue;
            if (LevelGrid.Instance.HasAnyEnemyOnGridPosition(neighborGridPosition, character.IsEnemy()))
            {
                listGridPosition.Add(neighborGridPosition);
                listTargetEnemy.Add(LevelGrid.Instance.GetCharacterAtGridPosition(neighborGridPosition));
            }
        }        
        if (listTargetEnemy.Count == 0) return;
        UpdateFocusTargetEnemyVisual(true);
        OnSelectTarget?.Invoke(listGridPosition, 0, false);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        if (listTargetEnemy.Count == 0) return;
        OnStartActing?.Invoke(this, EventArgs.Empty);
        state = State.BeforeAct;
        stateTimer = 2f;
        StartAction(onActionComplete);
    }
    public override void CancelAction()
    {
        base.CancelAction();
        UpdateFocusTargetEnemyVisual(false);
    }

    protected void UpdateFocusTargetEnemyVisual(bool isFocus)
    {
        foreach(BaseCharacter character in listTargetEnemy)
        {
            if (isFocus)
            {
                character.Focus();
            }
            else
            {
                character.Unfocus();
            }
        }
    }

    public override List<GridPosition> GetValidPositionsForAction()
    {
        List<GridPosition> validGridPositionList = new();
        GridPosition currentGridPosition = character.GetGridPosition();
        Vector3Int cubeCenter = OffsetToCube(currentGridPosition.x, currentGridPosition.z);

        for (int x = -Range; x <= Range; x++)
        {
            for (int y = Mathf.Max(-Range, -x - Range); y <= Mathf.Min(Range, -x + Range); y++)
            {
                int z = -x - y;

                Vector3Int cubePos = new Vector3Int(
                    cubeCenter.x + x,
                    cubeCenter.y + y,
                    cubeCenter.z + z
                );
                GridPosition testGridPosition = CubeToOffset(cubePos);

                // if (!LevelGrid.Instance.IsValidGridPosition(testGridPosition))
                // {
                //     continue;
                // }

                if (!IsGridPositionValidToTakeAction(testGridPosition))
                {
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
            LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition) &&
            LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsEnemy() != character.IsEnemy();
    }

    #region AI
    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        BaseCharacter enemy = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
        int actionValue = 100 + Mathf.RoundToInt((1 - enemy.GetInitiativeValue()) * 100);
        LevelGrid.Instance.SetActionValueAtGridPosition(gridPosition, actionValue);
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = actionValue
        };
    }

    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        return GetValidPositionsForAction();
    }

    public override void TakeActionAI(List<GridPosition> listGridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        foreach(GridPosition gridPosition in listGridPosition)
        {
            listTargetEnemy.Add(LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition));
            
        }
        ConfirmAction();
    }

    #endregion
}