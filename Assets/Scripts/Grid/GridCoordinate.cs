using System;

[Serializable]
public struct GridCoordinate

{
    public int x;
    public int z;

    public GridCoordinate(int x, int z)
    {
        this.x = x;
        this.z = z;
    }
}