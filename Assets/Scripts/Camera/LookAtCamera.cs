using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private bool invert;

    private Transform cameraTransform;

    private void Awake()
    {
        cameraTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        // Vector3 dir = - (cameraTransform.position - transform.position);

        // dir.y = 0f;

        // if (dir.sqrMagnitude < 0.0001f)
        //     return;

        // transform.rotation = Quaternion.LookRotation(dir);
        if (invert)
        {
            Vector3 dirToCamera = (cameraTransform.position - transform.position).normalized;
            transform.LookAt(transform.position + dirToCamera * -1);
        }
        else
        {
            transform.LookAt(cameraTransform);
        }
    }
}
