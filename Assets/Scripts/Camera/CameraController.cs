using Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private const float MIN_ZOOM = 2f;
    private const float MAX_ZOOM = 12f;
    private const float ZOOM_SPEED = 5f;
    private const float MOVE_SPEED = 10f;
    private const float ROTATION_SPEED = 100f;
    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera;
    private CinemachineTransposer cinemachineTransposer;
    private Vector3 targetFollowOffset;

    private void Start()
    {
        cinemachineTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        targetFollowOffset = cinemachineTransposer.m_FollowOffset;
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }

    private void HandleMovement()
    {
        Vector2 inputMoveDir = InputManager.Instance.GetCameraMoveVector();

        Vector3 moveVector = transform.forward * inputMoveDir.y + transform.right * inputMoveDir.x;
        transform.position += MOVE_SPEED * Time.deltaTime * moveVector;
    }

    private void HandleRotation()
    {
        Vector3 rotateVector = Vector3.zero;
        rotateVector.y = InputManager.Instance.GetCameraRotateAmount();
        transform.eulerAngles += ROTATION_SPEED * Time.deltaTime * rotateVector;
    }

    private void HandleZoom()
    {
        CinemachineTransposer cinemachineTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        float zoomIncreaseAmount = 1f;
        targetFollowOffset.y += InputManager.Instance.GetCameraZoomAmount() * zoomIncreaseAmount;
        targetFollowOffset.y = Mathf.Clamp(targetFollowOffset.y, MIN_ZOOM, MAX_ZOOM);
        cinemachineTransposer.m_FollowOffset = Vector3.Lerp(cinemachineTransposer.m_FollowOffset, targetFollowOffset, ZOOM_SPEED * Time.deltaTime);
    }
}
