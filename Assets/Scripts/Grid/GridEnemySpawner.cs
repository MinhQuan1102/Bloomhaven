using System;

[Serializable]
public struct GridEnemySpawner
{
    public GridCoordinate gridCoordinate;
    public BaseEnemyCharacter enemy;
    public int room;
}