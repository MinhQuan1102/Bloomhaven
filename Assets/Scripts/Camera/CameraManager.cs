using System;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
   [SerializeField] private CinemachineVirtualCamera mainCamera;
[SerializeField] private Vector3 lookOffset = new Vector3(0, 1.5f, 0);
    private void Start()
    {
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged;

        // HideActionCamera();
    }

    private void TurnManager_OnTurnChanged(BaseCharacter current, BaseCharacter prev)
    {
        // ShowActionCamera();
        // Vector3 targetPos = current.transform.position + lookOffset;
        if (current != null)
        {
            Vector3 targetPos = current.transform.position;

            // giữ nguyên chiều cao và góc nhìn
            Vector3 camPos = mainCamera.transform.position;
            targetPos.y = camPos.y;

            mainCamera.transform
                .DOMove(targetPos, 0.5f)
                .SetEase(Ease.OutCubic);
        }
    }


    private void BaseAction_OnAnyActionStarted(object sender, System.EventArgs e)
    {
        // switch (sender)
        // {
        //     case ShootAction shootAction:
        //         Unit shootingUnit = shootAction.GetUnit();
        //         Unit targetUnit = shootAction.GetTargetUnit();
        //         Vector3 cameraCharacterHeight = Vector3.up * 1.7f;
        //         Vector3 shootDirection = (targetUnit.GetWorldPosition() - shootingUnit.GetWorldPosition()).normalized;
        //         float shoulderOffsetAmount = 0.5f;
        //         Vector3 shoulderOffset = Quaternion.Euler(0, 90, 0) * shootDirection * shoulderOffsetAmount;
        //         Vector3 actionCameraPosition = shootingUnit.GetWorldPosition() + cameraCharacterHeight - shootDirection + shoulderOffset;
        //         actionCameraGameObject.transform.position = actionCameraPosition;
        //         actionCameraGameObject.transform.LookAt(targetUnit.GetWorldPosition() + cameraCharacterHeight);
        //         ShowActionCamera();
        //         break;
        // }
    }

    private void BaseAction_OnAnyActionCompleted(object sender, System.EventArgs e)
    {
        // switch (sender)
        // {
        //     case ShootAction shootAction:
        //         HideActionCamera();
        //         break;
        // }
    }


    // private void ShowActionCamera()
    // {
    //     actionCameraGameObject.SetActive(true);
    // }

    // private void HideActionCamera()
    // {
    //     actionCameraGameObject.SetActive(false);
    // }
}
