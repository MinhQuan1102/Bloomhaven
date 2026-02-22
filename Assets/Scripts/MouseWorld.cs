using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseWorld : Singleton<MouseWorld>
{
    [SerializeField] private LayerMask mousePlaneLayerMask;

    private void Update()
    {
        transform.position = GetPosition();
    }

    public static Vector3 GetPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
        Physics.Raycast(ray, out RaycastHit hitInfo, float.MaxValue, Instance.mousePlaneLayerMask);
        return hitInfo.point;
    }
}
