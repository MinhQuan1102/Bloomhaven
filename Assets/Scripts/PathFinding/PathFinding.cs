using System.Collections.Generic;
using UnityEngine;

public class PathFinding : Singleton<PathFinding>
{
    [SerializeField] private Transform gridDebugObjectPrefab;
    [SerializeField] private LayerMask obstacleLayerMask;
    private GridSystem<PathNode> gridSystem;


    public void Setup(int width, int height, float cellSize)
    {
        gridSystem = new GridSystem<PathNode>(width, height, cellSize, (GridPosition gridPosition) => new PathNode(gridPosition));
        gridSystem.CreateDebugObjects(gridDebugObjectPrefab);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                if (!LevelGrid.Instance.IsValidGridPosition(gridPosition))
                {
                    GetPathNode(x, z).SetIsWalkable(false);
                }
                Vector3 worldPosition = gridSystem.GetWorldPosition(gridPosition);
                float raycastOffsetDistance = 5f;
                if (Physics.Raycast(worldPosition + Vector3.down * raycastOffsetDistance, Vector3.up, raycastOffsetDistance * 2, obstacleLayerMask))
                {
                    GetPathNode(x, z).SetIsWalkable(false);
                }
            }
        }
    }

    public List<GridPosition> FindPath(GridPosition startPosition, GridPosition endPosition, bool isJump, out int pathLength)
    {
        BaseCharacter currentCharacterTurn = TurnManager.Instance.GetCurrentCharacterTurn();
        List<PathNode> openList = new();
        List<PathNode> closedList = new();

        PathNode startPathNode = gridSystem.GetGridObject(startPosition);
        PathNode endPathNode = gridSystem.GetGridObject(endPosition);
        openList.Add(startPathNode);

        for (int x = 0; x < gridSystem.GetWidth(); x++)
        {
            for (int z = 0; z < gridSystem.GetHeight(); z++)
            {
                GridPosition gridPosition = new(x, z);
                PathNode pathNode = gridSystem.GetGridObject(gridPosition);
                pathNode.SetGCost(int.MaxValue);
                pathNode.SetHCost(0);
                pathNode.CalculateFCost();
                pathNode.ResetCameFromPathNode();
            }
        }

        startPathNode.SetGCost(0);
        startPathNode.SetHCost(CalculateHeuristicDistance(startPosition, endPosition));
        startPathNode.CalculateFCost();

        while (openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostPathNode(openList);
            if (currentNode == endPathNode)
            {
                pathLength = endPathNode.GetFCost();
                return CalculatePath(endPathNode);
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach (PathNode neighborNode in GetNeighborList(currentNode))
            {
                if (closedList.Contains(neighborNode)) continue;
                if (!neighborNode.IsWalkable())
                {
                    closedList.Add(neighborNode);
                    continue;
                }
                GridPosition gridPosition = neighborNode.GetGridPosition();
                if (isJump)
                {
                    
                }
                else
                {
                    if (LevelGrid.Instance.HasAnyEnemyOnGridPosition(gridPosition, currentCharacterTurn.IsEnemy())) continue;
                }
                int tentativeGCost = currentNode.GetGCost() + 1;

                if (tentativeGCost < neighborNode.GetGCost())
                {
                    neighborNode.SetGCost(tentativeGCost);
                    neighborNode.SetHCost(CalculateHeuristicDistance(neighborNode.GetGridPosition(), endPosition));
                    neighborNode.CalculateFCost();
                    neighborNode.SetCameFromPathNode(currentNode);

                    if (!openList.Contains(neighborNode))
                    {
                        openList.Add(neighborNode);
                    }
                }
            }
        }

        pathLength = 0;
        return null;
    }

    private PathNode GetLowestFCostPathNode(List<PathNode> pathNodeList)
    {
        PathNode lowestFCostPathNode = pathNodeList[0];
        for (int i = 1; i < pathNodeList.Count; i++)
        {
            PathNode pathNode = pathNodeList[i];
            if (pathNode.GetFCost() < lowestFCostPathNode.GetFCost())
            {
                lowestFCostPathNode = pathNode;
            }
        }
        return lowestFCostPathNode;
    }

    private List<PathNode> GetNeighborList(PathNode currentNode)
    {
        List<PathNode> neighbourList = new List<PathNode>();
        GridPosition gridPosition = currentNode.GetGridPosition();

        if (gridPosition.x - 1 >= 0)
        {
            // Left
            neighbourList.Add(GetPathNode(gridPosition.x - 1, gridPosition.z + 0));
        }

        if (gridPosition.x + 1 < gridSystem.GetWidth())
        {
            // Right
            neighbourList.Add(GetPathNode(gridPosition.x + 1, gridPosition.z + 0));
        }

        if (gridPosition.z - 1 >= 0)
        {
            // Down
            neighbourList.Add(GetPathNode(gridPosition.x + 0, gridPosition.z - 1));
        }
        if (gridPosition.z + 1 < gridSystem.GetHeight())
        {
            // Up
            neighbourList.Add(GetPathNode(gridPosition.x + 0, gridPosition.z + 1));
        }

        bool oddRow = gridPosition.z % 2 == 1;
        if (oddRow)
        {
            if (gridPosition.x + 1 < gridSystem.GetWidth())
            {
                if (gridPosition.z - 1 >= 0)
                {
                    neighbourList.Add(GetPathNode(gridPosition.x + 1, gridPosition.z - 1));
                }
                if (gridPosition.z + 1 < gridSystem.GetHeight())
                {
                    neighbourList.Add(GetPathNode(gridPosition.x + 1, gridPosition.z + 1));
                }
            }
        }
        else
        {
            if (gridPosition.x - 1 >= 0)
            {
                if (gridPosition.z - 1 >= 0)
                {
                    neighbourList.Add(GetPathNode(gridPosition.x - 1, gridPosition.z - 1));
                }
                if (gridPosition.z + 1 < gridSystem.GetHeight())
                {
                    neighbourList.Add(GetPathNode(gridPosition.x - 1, gridPosition.z + 1));
                }
            }
        }
        return neighbourList;
    }

    private List<GridPosition> CalculatePath(PathNode endNode)
    {
        List<PathNode> pathNodeList = new List<PathNode>
        {
            endNode
        };
        PathNode currentNode = endNode;
        while (currentNode.GetCameFromPathNode() != null)
        {
            pathNodeList.Add(currentNode.GetCameFromPathNode());
            currentNode = currentNode.GetCameFromPathNode();
        }
        pathNodeList.Reverse();

        List<GridPosition> gridPositionList = new List<GridPosition>();
        foreach (PathNode pathNode in pathNodeList)
        {
            gridPositionList.Add(pathNode.GetGridPosition());
        }
        return gridPositionList;
    }

    private int CalculateHeuristicDistance(GridPosition gridPositionA, GridPosition gridPositionB)
    {
        Cube ca = CubeFromOffset(gridPositionA);
        Cube cb = CubeFromOffset(gridPositionB);
        return CubeDistance(ca, cb);
    }

    private PathNode GetPathNode(int x, int z)
    {
        return gridSystem.GetGridObject(new GridPosition(x, z));
    }

    private Cube CubeFromOffset(GridPosition pos)
    {
        int x = pos.x;
        int z = pos.z;

        int cubeX = x - (z - (z & 1)) / 2;
        int cubeZ = z;
        int cubeY = -cubeX - cubeZ;

        return new Cube(cubeX, cubeY, cubeZ);
    }

    private int CubeDistance(Cube a, Cube b)
    {
        return Mathf.Max(
            Mathf.Abs(a.x - b.x),
            Mathf.Abs(a.y - b.y),
            Mathf.Abs(a.z - b.z)
        );
    }

    private struct Cube
    {
        public int x, y, z;
        public Cube(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }
}