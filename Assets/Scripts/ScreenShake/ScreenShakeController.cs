using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShakeController : MonoBehaviour
{
    private void Start()
    {
        BaseAttackAction.OnAnyHit += BaseAttackAction_OnAnyHit;
        GrenadeProjectile.OnAnyGrenadeExploded += GrenadeProjectile_OnAnyGrenadeExploded;
    }

    private void BaseAttackAction_OnAnyHit(object sender, EventArgs e)
    {
        ScreenShake.Instance.Shake(0.5f);
    }

    private void GrenadeProjectile_OnAnyGrenadeExploded(object sender, EventArgs e)
    {
        ScreenShake.Instance.Shake(2f);
    }

    // private void ShootAction_OnAnyShoot(object sender, ShootAction.OnShootEventArgs e)
    // {
    //     ScreenShake.Instance.Shake();
    // }
}
