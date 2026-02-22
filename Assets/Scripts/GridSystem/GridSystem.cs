using System;
using System.Collections.Generic;
using UnityEngine;

public class GridSystem<TGridObject>
{
    // Constants & Static Fields
    private const float HEX_VERTICAL_OFFSET_MULTIPLIER = 0.75f;

    // Public & Serialize Fields

    // Private Fields
    private int width;
    private int height;
    private float cellSize;
    private TGridObject[,] gridObjectArray;

    public GridSystem(int width, int height, float cellSize, Func<GridPosition, TGridObject> createGridObject)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        gridObjectArray = new TGridObject[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new(x, z);
                Debug.DrawLine(GetWorldPosition(gridPosition), GetWorldPosition(gridPosition) + Vector3.right * 0.2f, Color.white, 1000);
                gridObjectArray[x, z] = createGridObject(gridPosition);
            }
        }
    }

    #region Custom Methods
    public void CreateDebugObjects(Transform debugPrefab)
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new(x, z);
                Transform debugTransform = GameObject.Instantiate(debugPrefab, GetWorldPosition(gridPosition), Quaternion.identity);
                GridDebugObject gridDebugObject = debugTransform.GetComponent<GridDebugObject>();
                gridDebugObject.SetGridObject(GetGridObject(gridPosition));
            }
        }
    }

    public bool IsValidGridPosition(GridPosition gridPosition)
    {
        return 
            gridPosition.x >= 0 && gridPosition.x < width &&
            gridPosition.z >= 0 && gridPosition.z < height;
    }
    #endregion

    #region Helper Methods
    public int GetWidth() => width;
    public int GetHeight() => height;
    #endregion

    #region Getters & Setters
    public Vector3 GetWorldPosition(GridPosition gridPosition)
    {
        Vector3 offset = gridPosition.z % 2 == 1 ? new Vector3(1, 0, 0) * cellSize * 0.5f : Vector3.zero;
        return new Vector3(gridPosition.x, 0, 0) * cellSize + new Vector3(0, 0, gridPosition.z) * cellSize * HEX_VERTICAL_OFFSET_MULTIPLIER + offset;
    }

    public GridPosition GetGridPosition(Vector3 worldPosition)
    {
        GridPosition roughXZ = new GridPosition(
            Mathf.RoundToInt(worldPosition.x / cellSize),
            Mathf.RoundToInt(worldPosition.z / cellSize / HEX_VERTICAL_OFFSET_MULTIPLIER)
        );
        bool oddRow = roughXZ.z % 2 == 1;
        List<GridPosition> neighborGridPositionList = new List<GridPosition>
        {
            roughXZ + new GridPosition(-1, 0),
            roughXZ + new GridPosition(1, 0),
            roughXZ + new GridPosition(0, 1),
            roughXZ + new GridPosition(0,-1),
            roughXZ + new GridPosition(oddRow ? +1 : -1, 1),
            roughXZ + new GridPosition(oddRow ? +1 : -1, -1)
        };

        GridPosition closestGridPosition = roughXZ;
        foreach (GridPosition neighborGridPosition in neighborGridPositionList)
        {
            if (Vector3.Distance(worldPosition, GetWorldPosition(neighborGridPosition)) < Vector3.Distance(worldPosition, GetWorldPosition(closestGridPosition)))
            {
                closestGridPosition = neighborGridPosition;
            }
        }
        return closestGridPosition;
    }

    public List<GridPosition> GetListNeighborGridPosition(GridPosition gridPosition)
    {
        bool oddRow = gridPosition.z % 2 == 1;
        return new List<GridPosition>
        {
            gridPosition + new GridPosition(-1, 0),
            gridPosition + new GridPosition(1, 0),
            gridPosition + new GridPosition(0, 1),
            gridPosition + new GridPosition(0,-1),
            gridPosition + new GridPosition(oddRow ? +1 : -1, 1),
            gridPosition + new GridPosition(oddRow ? +1 : -1, -1)
        };
    }

    public List<GridPosition> GetListStartingPosition()
    {
        List<GridPosition> listStartingPosition = new();
        foreach(TGridObject tGridObject in gridObjectArray)
        {
            if (tGridObject is GridObject gridObject)
            {
                if (gridObject.IsStartingGrid())
                {
                    listStartingPosition.Add(gridObject.GetGridPosition());
                }
            }
        }
        return listStartingPosition;
    }

    public TGridObject GetGridObject(GridPosition gridPosition) => gridObjectArray[gridPosition.x, gridPosition.z];
    #endregion
}
