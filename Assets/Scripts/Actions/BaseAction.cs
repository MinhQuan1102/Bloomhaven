using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(BaseCharacter))]
public abstract class BaseAction : MonoBehaviour
{
    public static Action<List<GridPosition>, int, bool> OnSelectTarget;
    public static event EventHandler OnConfirmAction;
    public static event EventHandler OnCancelAction;
    public static event EventHandler OnClearTarget;
    public static event EventHandler OnAnyActionStarted;
    public static event EventHandler OnAnyActionCompleted;
    protected int range = 1;
    protected int targetCount = 1;
    protected LineRenderer currentPathLine;
    protected BaseCharacter character;
    protected bool isActive;
    protected Action onActionComplete;
    protected virtual int Range => range;

    protected virtual void Awake()
    {
        character = GetComponent<BaseCharacter>();
    }

    protected void StartAction(Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        isActive = true;
        OnAnyActionStarted?.Invoke(this, EventArgs.Empty);
    }

    protected void CompleteAction()
    {
        isActive = false;
        if (character.IsActionQueueEmpty())
        {
            character.IncreaseActionDoneCount();
        }
        OnAnyActionCompleted?.Invoke(this, EventArgs.Empty);
        float delay = character.IsEnemy() ? 0.3f : 0f;

        DOVirtual.DelayedCall(delay, () => onActionComplete?.Invoke());
    }

    protected void EndAction()
    {
        isActive = false;
    }

    public abstract string GetActionName(BaseActionData actionData);
    public abstract string GetActionDesc(BaseActionData actionData);
    // public abstract string GetTextInCard();
    public abstract void Setup(BaseActionData actionData);
    public abstract void TakeAction(GridPosition gridPosition, Action onActionComplete);
    protected abstract bool IsGridPositionValidToTakeAction(GridPosition gridPosition);
    public abstract void ResetAction();
    public virtual bool CanPerformAction(out string message)
    {
        if (character.ContainsEffect(EStatusEffect.Stunned))
        {
            message = character.GetCharacterSO().Name + " is stunned";
            return false;
        }
        message = "";
        return true;
    }
    public virtual void ConfirmAction()
    {
        OnConfirmAction?.Invoke(this, EventArgs.Empty);
    }
    public virtual void CancelAction()
    {
        CharacterActionManager.Instance.SetSelectedAction(null);
        character.ClearActionQueue();
        OnCancelAction?.Invoke(this, EventArgs.Empty);
    }

    public virtual void ClearTarget()
    {
        OnClearTarget?.Invoke(this, EventArgs.Empty);
    }

    public bool IsValidGridPosition(GridPosition gridPosition)
    {
        return GetValidPositionsForAction().Contains(gridPosition);
    }
    public virtual List<GridPosition> GetValidPositionsForAction()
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

                if (!LevelGrid.Instance.IsValidGridPosition(testGridPosition))
                {
                    continue;
                }

                if (LevelGrid.Instance.HasAnyCharacterOnGridPosition(testGridPosition))
                {
                    continue;
                }

                validGridPositionList.Add(testGridPosition);
            }
        }

        return validGridPositionList;
    }


    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition, int range)
    {
        List<GridPosition> validGridPositionList = new();
        Vector3Int cubeCenter = OffsetToCube(unitGridPosition.x, unitGridPosition.z);
        for (int x = -range; x <= range; x++)
        {
            for (int y = Mathf.Max(-range, -x - range); y <= Mathf.Min(range, -x + range); y++)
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

    public virtual List<GridPosition> GetAllGridPositionInRange()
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

                if (LevelGrid.Instance.IsValidGridPosition(testGridPosition) && 
                    !LevelGrid.Instance.HasAnyCharacterOnGridPosition(testGridPosition)
                )
                {
                    validGridPositionList.Add(testGridPosition);
                }
            }
        }

        return validGridPositionList;
    }
    
    #region Get Grid Position By Condition
    public virtual List<GridPosition> GetEnemyGridPositionInRange()
    {
        return GetGridPositionsInRange(pos =>
            LevelGrid.Instance.HasAnyCharacterOnGridPosition(pos) &&
            LevelGrid.Instance.GetCharacterAtGridPosition(pos).IsEnemy() != character.IsEnemy()
        );
    }

    public virtual List<GridPosition> GetAllyGridPositionInRange()
    {
        return GetGridPositionsInRange(pos =>
            LevelGrid.Instance.HasAnyCharacterOnGridPosition(pos) &&
            LevelGrid.Instance.GetCharacterAtGridPosition(pos).IsEnemy() == character.IsEnemy()
        );
    }

    public virtual List<GridPosition> GetLootablePositionInRange()
    {
        return GetGridPositionsInRange(pos =>
            LevelGrid.Instance.HasAnyLootableOnGridPosition(pos)
        );
    }

    public virtual List<GridPosition> GetTrapPositionInRange()
    {
        return GetGridPositionsInRange(pos =>
            LevelGrid.Instance.HasAnyTrapOnGridPosition(pos)
        );
    }

    protected List<GridPosition> GetGridPositionsInRange(Func<GridPosition, bool> condition)
    {
        List<GridPosition> result = new();

        GridPosition currentGridPosition = character.GetGridPosition();
        Vector3Int cubeCenter = OffsetToCube(currentGridPosition.x, currentGridPosition.z);

        for (int x = -Range; x <= Range; x++)
        {
            for (int y = Mathf.Max(-Range, -x - Range); y <= Mathf.Min(Range, -x + Range); y++)
            {
                int z = -x - y;

                Vector3Int cubePos = new(
                    cubeCenter.x + x,
                    cubeCenter.y + y,
                    cubeCenter.z + z
                );

                GridPosition testGridPosition = CubeToOffset(cubePos);

                if (!LevelGrid.Instance.IsValidGridPosition(testGridPosition))
                    continue;

                if (condition(testGridPosition))
                {
                    result.Add(testGridPosition);
                }
            }
        }

        return result;
    }
    #endregion

    #region AI

    public abstract void TakeActionAI(List<GridPosition> gridPosition, Action onActionComplete);
    public abstract List<GridPosition> GetValidPositionsForActionAI();
    public abstract EnemyAIAction GetEnemyAIAction(GridPosition gridPosition);

    public EnemyAIAction GetBestEnemyAIAction(int priorityIndex)
    {
        List<EnemyAIAction> enemyAIActionList = new List<EnemyAIAction>();
        List<GridPosition> validGridPositionList = GetValidPositionsForActionAI();
        if (this is BaseMoveAction)
        {
            validGridPositionList.Add(character.GetGridPosition());
        }
        foreach (GridPosition gridPosition in validGridPositionList)
        {
            EnemyAIAction enemyAIAction = GetEnemyAIAction(gridPosition);
            enemyAIActionList.Add(enemyAIAction);
        }
        if (enemyAIActionList.Count == 0 || priorityIndex > enemyAIActionList.Count - 1 )
        {
            return null;
        }
        enemyAIActionList.Sort((EnemyAIAction a, EnemyAIAction b) => b.actionValue - a.actionValue);
        return enemyAIActionList[priorityIndex];
    }
    #endregion

    protected int GetDirectionIndex(GridPosition offset, bool isOddRow)
    {
        GridPosition[] dirs = isOddRow ? HexDirectionsOdd : HexDirectionsEven;

        for (int i = 0; i < dirs.Length; i++)
        {
            if (dirs[i].x == offset.x && dirs[i].z == offset.z)
            {
                return i;   
            }
        }

        return -1; 
    }

    protected int GetDirectionIndex(GridPosition attacker, GridPosition target)
    {
        GridPosition offset = target - attacker;
        bool isOdd = (attacker.z % 2) != 0;
        GridPosition[] dirs = isOdd ? HexDirectionsOdd : HexDirectionsEven;

        for (int i = 0; i < 6; i++)
            if (dirs[i].x == offset.x && dirs[i].z == offset.z)
                return i;

        return -1; // Không nằm trong 6 hướng (target không sát attacker)
    } 


    protected virtual List<GridPosition> GetStraightLine(GridPosition start, int directionIndex, int range)
    {
        List<GridPosition> result = new();

        GridPosition current = start;

        for (int i = 0; i < range; i++)
        {
            bool isOdd = (current.z % 2) != 0;
            GridPosition[] dirs = isOdd ? HexDirectionsOdd : HexDirectionsEven;

            current = current + dirs[directionIndex];

            if (!LevelGrid.Instance.IsValidGridPosition(current) 
                || !LevelGrid.Instance.HasAnyCharacterOnGridPosition(current)
                || !LevelGrid.Instance.GetCharacterAtGridPosition(current).IsEnemy()
            )
            break;

            result.Add(current);
        }

        return result;
    }

    protected void DrawPath(List<GridPosition> path)
    {
        ClearPath();
        List<GridPosition> temp = new List<GridPosition>(path);

        // Insert vào index 0
        temp.Insert(0, character.GetGridPosition());
        GameObject go = new GameObject("PathLine");
        currentPathLine = go.AddComponent<LineRenderer>();

        currentPathLine.positionCount = temp.Count;
        currentPathLine.startWidth = 0.4f;
        currentPathLine.endWidth = 0.4f;
        currentPathLine.material = new Material(Shader.Find("Sprites/Default"));

        for (int i = 0; i < temp.Count; i++)
        {
            currentPathLine.SetPosition(i, LevelGrid.Instance.GetWorldPosition(temp[i]));
        }
    }

    protected void ClearPath()
    {
        if (currentPathLine != null)
        {
            Destroy(currentPathLine.gameObject);
            currentPathLine = null;
        }
    }


    protected Vector3Int OffsetToCube(int x, int z)
    {
        int cx = x - (z - (z & 1)) / 2;
        int cz = z;
        int cy = -cx - cz;
        return new Vector3Int(cx, cy, cz);
    }

    protected GridPosition CubeToOffset(Vector3Int cube)
    {
        int z = cube.z;
        int x = cube.x + (z - (z & 1)) / 2;
        return new GridPosition(x, z);
    }

    protected readonly GridPosition[] HexDirectionsOdd = new GridPosition[] {
        new GridPosition(-1, 0),
        new GridPosition(0, 1),
        new GridPosition(1, 1),
        new GridPosition(1, 0),
        new GridPosition(1, -1),
        new GridPosition(0, -1)
    };

    protected readonly GridPosition[] HexDirectionsEven = new GridPosition[] {
        new GridPosition(-1, 0),
        new GridPosition(-1, 1),
        new GridPosition(0, 1),
        new GridPosition(1, 0),
        new GridPosition(0, -1),
        new GridPosition(-1, -1)
    };

    public int GetTargetCount() => targetCount;
    public void SetRange(int range) => this.range = range;
}
