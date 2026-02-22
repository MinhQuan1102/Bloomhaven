using System;
using UnityEngine;

public abstract class BaseProjectile : MonoBehaviour
{
    [SerializeField] protected TrailRenderer trailRenderer;
    [SerializeField] protected AnimationCurve arcYAnimationCurve;
    protected Vector3 targetPosition;
    protected Vector3 positionXZ;
    protected Action onActionComplete;
    protected float totalDistance;

    public virtual void Setup(GridPosition gridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        targetPosition = LevelGrid.Instance.GetWorldPosition(gridPosition);
        totalDistance = Vector3.Distance(transform.position, targetPosition);
        positionXZ = transform.position;
        positionXZ.y = 0;
    }
}