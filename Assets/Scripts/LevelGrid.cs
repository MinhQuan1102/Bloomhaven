using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelGrid : Singleton<LevelGrid>
{
    private int Width => LevelCreator.Instance.GetLevelDataSO().Width;
    private int Height => LevelCreator.Instance.GetLevelDataSO().Height;
    private readonly float cellSize = 2;
    [SerializeField] private Transform debugObjectPrefab;
    [SerializeField] private LayerMask obstacleLayerMask;
    private GridSystem<GridObject> gridSystem;

    protected override void Awake()
    {
        base.Awake();
        gridSystem = new GridSystem<GridObject>(Width, Height, cellSize, (GridPosition gridPosition) => new GridObject(gridPosition));
        gridSystem.CreateDebugObjects(debugObjectPrefab);

        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Height; z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                Vector3 worldPosition = gridSystem.GetWorldPosition(gridPosition);
                Vector3 halfExtents = new Vector3(
                    cellSize * 0.5f,
                    1f,                     // chiều cao check
                    cellSize * 0.2f
                );

                Collider[] hits = Physics.OverlapBox(
                    worldPosition,
                    halfExtents,
                    Quaternion.identity,
                    obstacleLayerMask
                );

                if (hits.Length > 0)
                {
                    SetValidGridPosition(gridPosition, false);
                }
            }
        }

        PathFinding.Instance.Setup(Width, Height, cellSize);
    }


    #region Custom Methods
    public bool IsValidGridPosition(GridPosition gridPosition)
    {
        if (gridSystem.IsValidGridPosition(gridPosition))
        {
            GridObject gridObject = gridSystem.GetGridObject(gridPosition);
            return gridObject.IsValid();
        }
        else
        {
            return false;
        }
    }

    public void SetValidGridPosition(GridPosition gridPosition, bool isValid)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetValid(isValid);
    }

    #endregion

    #region Getters & Setters
    public int GetWidth() => Width;
    public int GetHeight() => Height;
    public float GetCellSize() => cellSize;
    public Vector3 GetWorldPosition(GridPosition gridPosition) =>
        gridSystem.GetWorldPosition(gridPosition);

    public GridPosition GetGridPosition(Vector3 worldPosition) =>
        gridSystem.GetGridPosition(worldPosition);

    public GridObject GetGridObject(GridPosition gridPosition) =>
        gridSystem.GetGridObject(gridPosition);
    #endregion

    public List<GridPosition> GetListStartingPosition() => gridSystem.GetListStartingPosition();

    public void SetStartingPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetIsStartingGrid(true);
    }

    public bool IsStartingPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.IsStartingGrid();
    }


    #region Character
    public void AddCharacterAtGridPosition(GridPosition gridPosition, BaseCharacter character)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.AddCharacter(character);
    }

    public void RemoveCharacterAtGridPosition(GridPosition gridPosition, BaseCharacter character)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.RemoveCharacter(character);
    }

    public BaseCharacter GetCharacterAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetCharacter();
    }

    public bool HasAnyCharacterOnGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyCharacter();
    }

    public bool HasAnyAllyOnGridPosition(GridPosition gridPosition, BaseCharacter character)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyAlly(character);
    }

    public bool HasAnyEnemyOnGridPosition(GridPosition gridPosition, bool isEnemy)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyEnemy(isEnemy);
    }

    public void SetActionValueAtGridPosition(GridPosition gridPosition, int actionValue)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetActionValue(actionValue);
    }

    public List<GridPosition> GetListNeighborGridPosition(GridPosition gridPosition) => gridSystem.GetListNeighborGridPosition(gridPosition);
    public bool HasAnyAllyOnNeighborGridPositions(GridPosition gridPosition, BaseCharacter character)
    {
        foreach(GridPosition testGridPosition in GetListNeighborGridPosition(gridPosition))
        {
            if (!IsValidGridPosition(testGridPosition)) continue;
            if (HasAnyAllyOnGridPosition(testGridPosition, character)) return true;
        }
        return false;
    }
    #endregion

    #region Grid Content
    public void SetGridContentAtGridPosition(GridPosition gridPosition, GridContent gridContent)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetGridContent(gridContent);
    }

    public void RemoveGridContentAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetGridContent(null);
    }

    public GridContent GetGridContentAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetGridContent();
    }

    public bool HasAnyGridContentOnGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyGridContent();
    }

    public bool HasAnyLootableOnGridPosition(GridPosition gridPosition)
    {
        if (!HasAnyGridContentOnGridPosition(gridPosition)) return false;
        else
        {
            GridContent gridContent = GetGridContentAtGridPosition(gridPosition);
            return gridContent is ILootable;
        }
    }

    public bool HasAnyTrapOnGridPosition(GridPosition gridPosition)
    {
        if (!HasAnyGridContentOnGridPosition(gridPosition)) return false;
        else
        {
            GridContent gridContent = GetGridContentAtGridPosition(gridPosition);
            return gridContent is Trap;
        }
    }

    public bool HasAnyDoorOnGridPosition(GridPosition gridPosition)
    {
        if (!HasAnyGridContentOnGridPosition(gridPosition)) return false;
        else
        {
            GridContent gridContent = GetGridContentAtGridPosition(gridPosition);
            return gridContent is Door;
        }
    }

    public bool HasAnyObstacleOnGridPosition(GridPosition gridPosition)
    {
        if (!HasAnyGridContentOnGridPosition(gridPosition)) return false;
        else
        {
            GridContent gridContent = GetGridContentAtGridPosition(gridPosition);
            return gridContent is Obstacle;
        }
    }
    #endregion


}
