using UnityEngine;

public abstract class GridContent : MonoBehaviour
{
    protected GridPosition gridPosition;
    public abstract string GetName();
    public abstract string GetDesc();

    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.SetGridContentAtGridPosition(gridPosition, this);
    }

    protected void Remove()
    {
        LevelGrid.Instance.RemoveGridContentAtGridPosition(gridPosition);
        Destroy(gameObject);
    }
}