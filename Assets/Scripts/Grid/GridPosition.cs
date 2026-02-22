using System;
using UnityEngine;

public struct GridPosition : IEquatable<GridPosition>
{
    public int x;
    public int z;

    public GridPosition(int x, int z)
    {
        this.x = x;
        this.z = z;
    }

    public override bool Equals(object other)
    {
        return other is GridPosition gridPosition 
            && gridPosition.x == x 
            && gridPosition.z == z; 
    }

    public bool Equals(GridPosition other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(x, z);
    }

    public static bool operator ==(GridPosition a, GridPosition b)
    {
        return a.x == b.x && a.z == b.z;
    }

    public static bool operator !=(GridPosition a, GridPosition b)
    {
        return !(a == b);
    }

    public static GridPosition operator +(GridPosition a, GridPosition b)
    {
        return new GridPosition(a.x + b.x, a.z + b.z);
    }

    public static GridPosition operator -(GridPosition a, GridPosition b)
    {
        return new GridPosition(a.x - b.x, a.z - b.z);
    }

    public GridPosition Multiply(int scalar)
    {
        return new GridPosition(x * scalar, z * scalar);
    }

    public override string ToString()
    {
        return $"x: {x}; z: {z}";
    }

    public void SetNull()
    {
        x = -1;
        z = -1;
    }


    public readonly bool IsNull => x == -1 && z == -1;
}
