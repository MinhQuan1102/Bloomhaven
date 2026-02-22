using UnityEngine;

public static class GridUtils
{
    public static int Distance(GridPosition a, GridPosition b)
    {
        Vector3Int ac = OffsetToCube(a);
        Vector3Int bc = OffsetToCube(b);

        return Mathf.Max(
            Mathf.Abs(ac.x - bc.x),
            Mathf.Abs(ac.y - bc.y),
            Mathf.Abs(ac.z - bc.z)
        );
    }

    private static Vector3Int OffsetToCube(GridPosition p)
    {
        int x = p.x - (p.z - (p.z & 1)) / 2;
        int z = p.z;
        int y = -x - z;
        return new Vector3Int(x, y, z);
    }
}