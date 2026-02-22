using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BaseTargetAllyAction : BaseAction
{
    public event EventHandler OnStartActing;
    public event EventHandler OnStopActing;
    private enum State
    {
        BeforeAct,
        AfterAct
    }
    protected List<BaseCharacter> listTargetAlly = new();
    private const float ROTATE_SPEED = 20f;
    private State state;
    private float stateTimer;

    protected void Update()
    {
        if (!isActive) return;
        stateTimer -= Time.deltaTime;
        switch(state)
        {
            case State.BeforeAct:
                Vector3 aimDirection = (listTargetAlly[0].GetWorldPosition() - character.GetWorldPosition()).normalized;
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
                stateTimer = 0.5f;
                foreach(BaseCharacter ally in listTargetAlly)
                {
                    ExecuteAction(ally);
                }
                listTargetAlly.Clear();
                // OnAnySwordHit?.Invoke(this, EventArgs.Empty);
                break;
            case State.AfterAct:
                OnStopActing?.Invoke(this, EventArgs.Empty);
                CompleteAction();
                break;
        }
    }

    public override string GetActionName(BaseActionData actionData) => "";
    public override string GetActionDesc(BaseActionData actionData)
    {
        if (actionData.Range > 0)
        {
            return $"Range {actionData.Range}";
        }
        return "Self";
    }
    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (!character.IsEnemy() && actionData.Range == 0)
            {
                TakeAction(character.GetGridPosition(), CharacterActionManager.Instance.ExecuteNextAction);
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
        listTargetAlly.Clear();
        List<GridPosition> listGridPosition = new();
        listGridPosition.Add(gridPosition);
        listTargetAlly.Add(LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition));
        UpdateFocusTargetEnemyVisual(true);
        OnSelectTarget?.Invoke(listGridPosition, 0, false);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        if (listTargetAlly.Count == 0) return;
        OnStartActing?.Invoke(this, EventArgs.Empty);
        state = State.BeforeAct;
        stateTimer = 1f;
        UpdateFocusTargetEnemyVisual(true);
        StartAction(onActionComplete);
    }
    public override void CancelAction()
    {
        base.CancelAction();
        UpdateFocusTargetEnemyVisual(false);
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
            LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsEnemy() == character.IsEnemy();
    }

    protected void UpdateFocusTargetEnemyVisual(bool isFocus)
    {
        foreach(BaseCharacter character in listTargetAlly)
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

    #region AI
    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        BaseCharacter ally = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
        int actionValue = 100 + Mathf.RoundToInt((1 - ally.GetHealthNormalized()) * 100);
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
        listTargetAlly.Clear();
        foreach(GridPosition gridPosition in listGridPosition)
        {
            listTargetAlly.Add(LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition));
            
        }
        ConfirmAction();
    }

    #endregion
}