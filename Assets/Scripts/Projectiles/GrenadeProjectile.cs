using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeProjectile : BaseProjectile
{
    public static event EventHandler OnAnyGrenadeExploded;
    [SerializeField] private Transform grenadeExplosionVfxPrefab;

    private void Update()
    {
        Vector3 moveDir = (targetPosition - positionXZ).normalized;
        float moveSpeed = 15f;
        positionXZ += moveDir * moveSpeed * Time.deltaTime;
        float distance = Vector3.Distance(positionXZ, targetPosition);
        float distanceNormalized = 1 - distance / totalDistance;
        float maxHeight = totalDistance / 4f;
        float positionY = arcYAnimationCurve.Evaluate(distanceNormalized) * maxHeight;
        transform.position = new Vector3(positionXZ.x, positionY, positionXZ.z);

        float reachedTargetDistance = 0.2f;
        if (Vector3.Distance(positionXZ, targetPosition) < reachedTargetDistance)
        {
            trailRenderer.transform.parent = null;
            onActionComplete();
            OnAnyGrenadeExploded?.Invoke(this, EventArgs.Empty);
            Instantiate(grenadeExplosionVfxPrefab, targetPosition + Vector3.up * 1f, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    public override void Setup(GridPosition gridPosition, Action onActionComplete)
    {
        base.Setup(gridPosition, onActionComplete);
        trailRenderer.gameObject.SetActive(true);
    }
}
