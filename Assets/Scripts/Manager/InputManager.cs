using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    public Vector2 GetMouseScreenPosition()
    {
        return Input.mousePosition;
    }

    public bool IsMouseButtonDown()
    {
        return Input.GetMouseButtonDown(0);
    }

    public Vector3 GetTouchScreenPosition()
    {
        return Input.GetTouch(0).position;
    }
    
    public bool IsTouch()
    {
        return Input.touchCount > 0;
    }

     public Vector2 GetCameraMoveVector()
    {
        Vector2 inputMoveVector = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
        {
            inputMoveVector.y = 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputMoveVector.y = -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputMoveVector.x = -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputMoveVector.x = 1f;
        }
        return inputMoveVector;
    }

    public float GetCameraRotateAmount()
    {
        float rotateAmount = 0f;
        if (Input.GetKey(KeyCode.Q))
        {
            rotateAmount = 1f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotateAmount = -1f;
        }
        return rotateAmount;
    }

    public float GetCameraZoomAmount()
    {
        float zoomAmount = 0f;
        if (Input.mouseScrollDelta.y > 0)
        {
            zoomAmount = 1f;
        }
        if (Input.mouseScrollDelta.y < 0)
        {
            zoomAmount = -1f;
        }
        return zoomAmount;
    }
}