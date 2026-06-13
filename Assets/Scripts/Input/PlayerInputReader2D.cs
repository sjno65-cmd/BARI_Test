using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader2D : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private bool useArrowKeys = true;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    public Vector2 ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return Vector2.zero;
        }

        float x = 0f;
        float y = 0f;

        if (keyboard.aKey.isPressed)
        {
            x -= 1f;
        }

        if (keyboard.dKey.isPressed)
        {
            x += 1f;
        }

        if (keyboard.sKey.isPressed)
        {
            y -= 1f;
        }

        if (keyboard.wKey.isPressed)
        {
            y += 1f;
        }

        if (useArrowKeys)
        {
            if (keyboard.leftArrowKey.isPressed)
            {
                x -= 1f;
            }

            if (keyboard.rightArrowKey.isPressed)
            {
                x += 1f;
            }

            if (keyboard.downArrowKey.isPressed)
            {
                y -= 1f;
            }

            if (keyboard.upArrowKey.isPressed)
            {
                y += 1f;
            }
        }

        Vector2 input = new Vector2(x, y);

        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }

        return input;
    }

    public bool WasPrimaryAttackPressedThisFrame()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
        {
            return false;
        }

        return mouse.leftButton.wasPressedThisFrame;
    }

    public Vector2 ReadAimDirection(Vector3 worldOrigin)
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
        {
            return Vector2.right;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            return Vector2.right;
        }

        Vector2 mouseScreenPosition = mouse.position.ReadValue();

        float zDistance = Mathf.Abs(targetCamera.transform.position.z - worldOrigin.z);

        Vector3 screenPoint = new Vector3(
            mouseScreenPosition.x,
            mouseScreenPosition.y,
            zDistance
        );

        Vector3 mouseWorldPosition = targetCamera.ScreenToWorldPoint(screenPoint);

        Vector2 direction = mouseWorldPosition - worldOrigin;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            return Vector2.right;
        }

        return direction.normalized;
    }
}