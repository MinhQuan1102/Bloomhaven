using System;
using System.Collections.Generic;

[Serializable]
public struct GridTrapSpawner
{
    public GridCoordinate gridCoordinate;
    public List<EStatusEffect> listEffect;
    public int room;
}