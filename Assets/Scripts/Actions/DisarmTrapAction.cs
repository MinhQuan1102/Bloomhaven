using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DisarmTrapAction : BaseAction
{
    public event EventHandler OnStartActing;
    private enum State
    {
        BeforeAct,
        AfterAct
    }
    private List<GridPosition> listTrapGridPosition = new();
    private List<Trap> listTrapToDisarm = new();
    private State state;
    private float stateTimer;
    private const float ROTATE_SPEED = 20f;

    protected void Update()
    {
        if (!isActive) return;
        stateTimer -= Time.deltaTime;
        switch(state)
        {
            case State.BeforeAct:
                Vector3 aimDirection = (listTrapToDisarm[0].transform.position - character.GetWorldPosition()).normalized;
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
                stateTimer = 1f;
                listTrapToDisarm[0].Disarm();
                // listTrapGridPosition.Clear();
                // OnAnySwordHit?.Invoke(this, EventArgs.Empty);
                break;
            case State.AfterAct:
                CompleteAction();
                break;
        }
    }

    public override string GetActionName(BaseActionData baseActionData)
    {
        if (baseActionData.Range == 1)
        {
            return "Disarm one adjacent trap";
        }  
        else
        {
            return $"Disarm one trap within range {baseActionData.Range}";
        }
    }

    public override string GetActionDesc(BaseActionData actionData) => "";

    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
            LevelGrid.Instance.HasAnyTrapOnGridPosition(gridPosition);
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        if (LevelGrid.Instance.GetGridContentAtGridPosition(gridPosition) is Trap trap)
        {
            listTrapGridPosition.Add(gridPosition);
            listTrapToDisarm.Add(trap);
        }
        OnSelectTarget?.Invoke(listTrapGridPosition, 0, false);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        if (listTrapGridPosition.Count == 0) return;
        OnStartActing?.Invoke(this, EventArgs.Empty);
        state = State.BeforeAct;
        stateTimer = 0.5f;
        StartAction(onActionComplete);
    }

    public void Acting()
    {
        OnStartActing?.Invoke(this, EventArgs.Empty);
    }

    public override void ResetAction()
    {
        listTrapGridPosition?.Clear();
    }

    public override void TakeActionAI(List<GridPosition> gridPosition, Action onActionComplete)
    {
        throw new NotImplementedException();
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        throw new NotImplementedException();
    }

    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        throw new NotImplementedException();
    }

}