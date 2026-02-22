using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PushAction : BaseAction
{
    // Constants & Static Fields
    private const float PUSH_SPEED = 25f;
    private const float STOPPING_DISTANCE = 0.1f;
     // Private Fields
    protected List<Vector3> listPosition = new();
    protected List<GridPosition> listPathGridPosition = new();
    protected List<GridPosition> listPathGridPositionToPush = new();
    private GridPosition gridPositionToPush;
    protected BaseCharacter targetEnemy;
    private int pushRange = 2;
    [SerializeField] private bool isAfterAttack;

    [SerializeField] private int currentPositionIndex;

    private void Update()
    {
        if (!isActive) return;
        Vector3 targetPosition = listPosition[currentPositionIndex];
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        // transform.forward = Vector3.Lerp(transform.forward, moveDirection, ROTATE_SPEED * Time.deltaTime);
        if (Vector3.Distance(targetPosition, transform.position) > STOPPING_DISTANCE)
        {
            transform.position += moveDirection * PUSH_SPEED * Time.deltaTime;
        }
        else
        {
            currentPositionIndex++;
            if (currentPositionIndex >= listPosition.Count)
            {
                if (isAfterAttack)
                {
                    EndAction();
                    BaseAction attackAction = CharacterActionManager.Instance.GetCurrentActionInQueue();
                    CharacterActionManager.Instance.SetSelectedAction(attackAction, false);
                    attackAction.ConfirmAction();
                }
                else
                {
                    CompleteAction();
                }
                listPathGridPosition.Clear();
                listPosition.Clear();
                currentPositionIndex = 0;
                // currentGridPosition = character.GetGridPosition();
                // OnAnyCharacterStopMoving?.Invoke(this, EventArgs.Empty);
                // OnStopMoving?.Invoke(this, EventArgs.Empty);
                return;
            }
        }
    }

    public override string GetActionName(BaseActionData actionData) => "Push";
    public override string GetActionDesc(BaseActionData actionData) => $"Push {pushRange}";
    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        pushRange = actionData.AttackAction.PushRange;

    }

    public void Push(List<GridPosition> listGridPosition)
    {
        for (int i = 0; i < listGridPosition.Count; i++)
        {
            GridPosition pathGridPosition = listGridPosition[i];
            listPosition.Add(LevelGrid.Instance.GetWorldPosition(pathGridPosition));
            listPathGridPosition.Add(pathGridPosition);
        }
        StartAction(onActionComplete);
    }

    public void SetTargetEnemy(BaseCharacter target)
    {
        targetEnemy = target;
    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        // Khi chưa chọn enemy thì ô nào có enemy mới hợp lệ
        if (targetEnemy == null)
        {
            return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
                LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition) &&
                LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsEnemy() != character.IsEnemy();
        }
        // Khi đã chọn enemy thì chọn ô trống để đẩy
        else
        {
            return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
                !LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition) &&
                listPathGridPositionToPush.Any((pos) => pos.x == gridPosition.x && pos.z == gridPosition.z);
        }
    }

    public override List<GridPosition> GetValidPositionsForAction()
    {
        if (targetEnemy == null)
        {
            GridPosition currentGridPosition = character.GetGridPosition();
            return GetValidActionGridPositionList(currentGridPosition, Range);
        }
        else
        {
            return listPathGridPositionToPush;
        }
        // if (targetEnemy == null) return null;
        // GridPosition targetPosition = targetEnemy.GetGridPosition();
        // int dirIndex = GetDirectionIndex(character.GetGridPosition(), targetPosition);
        // return GetStraightLine(targetPosition, dirIndex, range - 1);
    }

    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition, int range)
    {
        List<GridPosition> validGridPositionList = new();
        Vector3Int cubeCenter = OffsetToCube(unitGridPosition.x, unitGridPosition.z);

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

                if (!IsGridPositionValidToTakeAction(testGridPosition))
                {
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        // Khi chưa chọn địch để đẩy -> chọn địch để đẩy
        this.onActionComplete = onActionComplete;
        currentPositionIndex = 0;
        if (targetEnemy == null)
        {
            int dirIndex = GetDirectionIndex(character.GetGridPosition(), gridPosition);
            if (dirIndex == -1)
            {
                // return;
            }
            listPathGridPositionToPush.Clear();
            var straightPositions = GetStraightLine(gridPosition, dirIndex, pushRange);
            listPathGridPositionToPush.AddRange(straightPositions);

            targetEnemy = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
            OnSelectTarget?.Invoke(listPathGridPositionToPush, 0, false);
        }
        // Khi đã chọn địch để đẩy -> chọn vị trí để đẩy
        else
        {
            int positionIndex = listPathGridPositionToPush.IndexOf(gridPosition);
            listPathGridPositionToPush.RemoveRange(positionIndex + 1, listPathGridPositionToPush.Count - (positionIndex + 1));
            gridPositionToPush = gridPosition;
            OnSelectTarget?.Invoke(new List<GridPosition> { gridPositionToPush }, 0, false);
        }
    }

    public override void ConfirmAction()
    {
        // Khi đã chọn vị trí để đẩy -> đẩy địch
        if (!gridPositionToPush.IsNull)
        {
            PushAction enemyPushAction = targetEnemy.GetAction<PushAction>();
            enemyPushAction.SetIsAfterAttack(true);
            enemyPushAction.Push(listPathGridPositionToPush);
        }
    }

    public override void CancelAction()
    {
        base.CancelAction();
    }

    public override void ResetAction()
    {
        listPosition?.Clear();
        listPathGridPosition?.Clear();
        gridPositionToPush.SetNull();
        isAfterAttack = false;
        targetEnemy = null;
    }

    protected override List<GridPosition> GetStraightLine(GridPosition start, int directionIndex, int range)
    {
        List<GridPosition> result = new();

        GridPosition current = start;

        for (int i = 0; i < range; i++)
        {
            bool isOdd = (current.z % 2) != 0;
            GridPosition[] dirs = isOdd ? HexDirectionsOdd : HexDirectionsEven;

            current = current + dirs[directionIndex];

            if (!LevelGrid.Instance.IsValidGridPosition(current) 
                || LevelGrid.Instance.HasAnyCharacterOnGridPosition(current)
            )
            continue;

            result.Add(current);
        }

        return result;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        throw new NotImplementedException();
    }

    public override void TakeActionAI(List<GridPosition> gridPosition, Action onActionComplete)
    {
        throw new NotImplementedException();
    }

    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        throw new NotImplementedException();
    }

    public void SetIsAfterAttack(bool isAfterAttack) => this.isAfterAttack = isAfterAttack;
}