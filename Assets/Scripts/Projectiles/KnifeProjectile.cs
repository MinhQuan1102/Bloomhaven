using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeProjectile : BaseProjectile
{
    // public static event EventHandler OnAnyGrenadeExploded;
    // [SerializeField] private Transform grenadeExplosionVfxPrefab;
    

    private void Update()
    {
        Vector3 moveDir = (targetPosition - positionXZ).normalized;
        float moveSpeed = 20f;
        positionXZ += moveDir * moveSpeed * Time.deltaTime;
        float distance = Vector3.Distance(positionXZ, targetPosition);
        float distanceNormalized = 1 - distance / totalDistance;
        float maxHeight = totalDistance / 4f;
        float positionY = arcYAnimationCurve.Evaluate(distanceNormalized) * maxHeight;
        transform.position = new Vector3(positionXZ.x, positionY, positionXZ.z);

        float reachedTargetDistance = 0.2f;
        if (Vector3.Distance(positionXZ, targetPosition) < reachedTargetDistance)
        {
            // float damageRadius = 4f;
            // Collider[] colldierArray = Physics.OverlapSphere(targetPosition, damageRadius);
            // foreach (Collider collider in colldierArray)
            // {
            //     if (collider.TryGetComponent<Unit>(out Unit unit))
            //     {
            //         unit.Damage(30);
            //     }
            //     if (collider.TryGetComponent<DestructibleCrate>(out DestructibleCrate crate))
            //     {
            //         crate.Damage();
            //     }
            // }
            // OnAnyGrenadeExploded?.Invoke(this, EventArgs.Empty);
            trailRenderer.transform.parent = null;
            onActionComplete();
            // Instantiate(grenadeExplosionVfxPrefab, targetPosition + Vector3.up * 1f, Quaternion.identity);
            Destroy(gameObject);
        }
    }
  
}
