using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseMoveAction : BaseAction
{
    // Events
    public static event EventHandler OnAnyCharacterStartMoving;
    public static event EventHandler OnAnyCharacterStopMoving;
    public static event EventHandler OnSelectNewMovePosition;
    public event EventHandler OnStartMoving;
    public event EventHandler OnStopMoving;

    // Constants & Static Fields
    private const float MOVE_SPEED = 4f;
    private const float JUMP_SPEED = 8f;
    private const float ROTATE_SPEED = 25f;
    private const float STOPPING_DISTANCE = 0.1f;
    // Public & Serialize Fields

    // Private Fields
    [SerializeField] protected List<Vector3> listPosition = new();
    [SerializeField] protected List<GridPosition> listPathGridPosition = new();
    protected GridPosition currentGridPosition;
    private int currentPositionIndex;
    private int stepsTaken;
    private bool isJump;
    private bool isSteppingOnTrap;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Update()
    {
        if (!isActive || isSteppingOnTrap) return;
        Vector3 targetPosition = listPosition[currentPositionIndex];
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        transform.forward = Vector3.Lerp(transform.forward, moveDirection, ROTATE_SPEED * Time.deltaTime);
        if (Vector3.Distance(targetPosition, transform.position) > STOPPING_DISTANCE)
        {
            float speed = isJump ? JUMP_SPEED : MOVE_SPEED;
            transform.position += moveDirection * speed * Time.deltaTime;
        }
        else
        {
            currentPositionIndex++;
            stepsTaken++;
            if (currentPositionIndex >= listPosition.Count)
            {
                EndAction();
                listPathGridPosition.Clear();
                listPosition.Clear();
                currentGridPosition = character.GetGridPosition();
                OnAnyCharacterStopMoving?.Invoke(this, EventArgs.Empty);
                OnStopMoving?.Invoke(this, EventArgs.Empty);
                if (HasFinishedMoving() || character.IsEnemy())
                {
                    CompleteAction();
                }
                return;
            }
        }
    }

    public override string GetActionName(BaseActionData actionData) => $"Move {actionData.Range}";
    public override string GetActionDesc(BaseActionData actionData)
    {
        if (isJump) return "Jump";
        return "";
    }
    public override bool CanPerformAction(out string message)
    {
        if (character.ContainsEffect(EStatusEffect.Immobilized))
        {
            message = character.GetCharacterSO().Name + " is immobilzed";
            return false;
        }
        return base.CanPerformAction(out message);
    }
    public bool HasFinishedMoving() => stepsTaken >= range;
    public void SetIsSteppingOnTrap(bool isSteppingOnTrap)
    {
        this.isSteppingOnTrap = isSteppingOnTrap;
        if (isSteppingOnTrap)
        {
            OnStopMoving?.Invoke(this, EventArgs.Empty);
        }
    }

    public void CheckAndUpdateListPositionWhenStepOnTrap()
    {
        if (listPosition == null) return;
        // Khi dẫm phải bẫy choáng / cấm đi thì update lại list position di chuyển để đi nốt ô đó
        if (!character.CanMove())
        {
            currentPositionIndex = Mathf.Clamp(
                currentPositionIndex,
                0,
                listPosition.Count - 1
            );

            int removeCount = listPosition.Count - (currentPositionIndex + 1);
            if (removeCount > 0)
            {
                listPosition.RemoveRange(currentPositionIndex + 1, removeCount);
            }
        }

    }   
    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        isJump = actionData.MoveAction.IsJump;
    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
            !LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition) && 
            !LevelGrid.Instance.HasAnyObstacleOnGridPosition(gridPosition);
    }

    public override List<GridPosition> GetAllGridPositionInRange()
    {
        return GetValidPositionsForAction();
    }

    public override List<GridPosition> GetValidPositionsForAction()
    {
        int range = Range - stepsTaken;
        GridPosition characterPosition = character.GetGridPosition();

        List<GridPosition> listPosition = new();
        if (isJump)
        {
            listPosition = GetValidActionGridPositionList(characterPosition, range);
        } 
        else
        {
            listPosition = GetReachableTiles(currentGridPosition, range);
        }

        // Nếu không phải vị trí nhân vật, trừ đường đã đi
        if (currentGridPosition != characterPosition)
        {
            int adjustedRange = Range - listPathGridPosition.Count - stepsTaken;
            listPosition = GetReachableTiles(currentGridPosition, adjustedRange);
            listPosition.RemoveAll(p => listPathGridPosition.Contains(p));
        }
        return listPosition;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        if (!IsGridPositionValidToTakeAction(gridPosition)) return;
        this.onActionComplete = onActionComplete;
        List<GridPosition> currentListPathPosition = PathFinding.Instance.FindPath(currentGridPosition, gridPosition, isJump, out int pathLength);
        currentPositionIndex = 0;
        // listPosition = new List<Vector3>();
        for (int i = 1; i < currentListPathPosition.Count; i++)
        {
            GridPosition pathGridPosition = currentListPathPosition[i];
            listPosition.Add(LevelGrid.Instance.GetWorldPosition(pathGridPosition));
            listPathGridPosition.Add(pathGridPosition);
        }
        DrawPath(listPathGridPosition);
        OnSelectTarget?.Invoke(listPathGridPosition, 0, false);
        currentGridPosition = gridPosition;
        OnSelectNewMovePosition?.Invoke(this, EventArgs.Empty);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        ClearPath();
        OnAnyCharacterStartMoving?.Invoke(this, EventArgs.Empty);
        OnStartMoving?.Invoke(this, EventArgs.Empty);
        StartAction(onActionComplete);
    }

    public override void CancelAction()
    {
        base.CancelAction();
        ResetAction();
    }

    public override void ResetAction()
    {
        ClearPath();
        currentGridPosition = character.GetGridPosition();
        listPosition?.Clear();
        listPathGridPosition?.Clear();
        stepsTaken = 0;
    }

    public override void ClearTarget()
    {
        base.ClearTarget();
        currentGridPosition = character.GetGridPosition();
        listPosition?.Clear();
        listPathGridPosition?.Clear();
    }

    private List<GridPosition> GetReachableTiles(GridPosition start, int range, bool isEnemy = false)
    {
        Queue<(GridPosition pos, int dist)> queue = new();
        HashSet<GridPosition> visited = new();
        List<GridPosition> reachable = new();

        queue.Enqueue((start, 0));
        visited.Add(start);

        while (queue.Count > 0)
        {
            var (current, dist) = queue.Dequeue();

            if (dist > 0)
                reachable.Add(current);

            if (dist == range)
                continue;

            foreach (var neighbor in LevelGrid.Instance.GetListNeighborGridPosition(current))
            {
                if (!LevelGrid.Instance.IsValidGridPosition(neighbor))
                    continue;

                // Không đi xuyên qua nhân vật khác
                if (LevelGrid.Instance.HasAnyEnemyOnGridPosition(neighbor, character.IsEnemy()))
                    continue;

                if (LevelGrid.Instance.HasAnyObstacleOnGridPosition(neighbor))
                    continue;

                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue((neighbor, dist + 1));
                }
            }
        }
        // if (isEnemy)
        // {
        //     reachable.Add(start);
        // }

        return reachable;
    }




    // public override List<GridPosition> GetValidPositionsForAction()
    // {

    // }
    #region AI

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        // Càng nhiều địch trong tầm đánh thì actionValue càng cao
        int attackRange = character.FindNextAttackRange();
        int totalDistanceScore = 0;
        int enemyCount = 0;
        if (attackRange > 0)
        {
            // Có đánh -> di chuyển tới nơi cách địch tầm dánh và đánh dc nhiều địch nhất
            List<GridPosition> playerPositionsInRange = character.GetAction<BaseAttackAction>().GetValidActionGridPositionList(gridPosition, attackRange);
            foreach (GridPosition playerPosition in playerPositionsInRange)
            {
                int distance = GridUtils.Distance(gridPosition, playerPosition);

                int diff = Mathf.Abs(distance - attackRange);

                int distanceScore = Mathf.Max(0, 100 - diff * 30);

                totalDistanceScore += distanceScore;
            }

            enemyCount = playerPositionsInRange.Count;
        }
        else
        {
            // Ko đánh -> di chuyển tới kẻ địch gần nhất
            List<GridPosition> players = character
                .GetAction<BaseAttackAction>()
                .GetValidActionGridPositionList(gridPosition, 5);

            if (players.Count > 0)
            {
                int minDistance = int.MaxValue;

                foreach (GridPosition playerPos in players)
                {
                    int distance = GridUtils.Distance(gridPosition, playerPos);
                    if (distance < minDistance)
                        minDistance = distance;
                }

                // Càng gần -> điểm càng cao
                int distanceScore = Mathf.Max(0, 100 - minDistance * 20);

                totalDistanceScore += distanceScore;
                // enemyCount = players.Count;
            }
        }


        int targetScore = enemyCount * 50;
        // --- 4. ACTION VALUE ---
        int actionValue = totalDistanceScore + targetScore;

        // // Ưu tiên vị trí hiện tại hơn
        // bool isCurrentGrid = gridPosition == character.GetGridPosition();
        // if (isCurrentGrid)
        // {
        //     actionValue += 1000; 
        // }

        // Nếu có đồng đội đứng ô này thì ko chọn
        if (LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition) != null
        )
        {
            bool hasAllyAtGrid = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsEnemy() == character.IsEnemy();
            if (hasAllyAtGrid) actionValue = 0;   
        }

        // Ko chọn ô nào có cửa
        if (LevelGrid.Instance.HasAnyDoorOnGridPosition(gridPosition))
        {
            actionValue = 0;
        }

        // Nếu có trap thì ko ưu tiên
        if (LevelGrid.Instance.HasAnyTrapOnGridPosition(gridPosition))
        {
            actionValue -= 100; 
        }

        int moveCost = GridUtils.Distance(character.GetGridPosition(), gridPosition);
        // actionValue -= moveCost * 50;
        LevelGrid.Instance.SetActionValueAtGridPosition(gridPosition, actionValue);
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = actionValue
        };
    }
    
    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        return GetReachableTiles(character.GetGridPosition(), range, true);
    }

    public override void TakeActionAI(List<GridPosition> listGridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        GridPosition gridPosition = listGridPosition[0];
        if (gridPosition == character.GetGridPosition()) CompleteAction();
        if (!IsGridPositionValidToTakeAction(gridPosition))
        {
            CompleteAction();
            return;
        }
        currentGridPosition = character.GetGridPosition();
        List<GridPosition> currentListPathPosition = PathFinding.Instance.FindPath(currentGridPosition, gridPosition, isJump, out int pathLength);
        currentPositionIndex = 0;
        // listPosition = new List<Vector3>();
        for (int i = 1; i < currentListPathPosition.Count; i++)
        {
            GridPosition pathGridPosition = currentListPathPosition[i];
            listPosition.Add(LevelGrid.Instance.GetWorldPosition(pathGridPosition));
        }
        ConfirmAction();
    }
    #endregion

}
