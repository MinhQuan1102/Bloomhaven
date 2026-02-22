using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class LevelDataSO : ScriptableObject
{
    public int Width;
    public int Height;
    public List<GridCoordinate> listStartingPosition;
    public List<GridEnemySpawner> listEnemySpawner;
    public List<GridTrapSpawner> listTrapSpawner;
    public List<GridContentSpawner> listGoldSpawner;
    public List<GridContentSpawner> listChestSpawner;
}
