using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference left;
    [SerializeField] private InputActionReference right;

    public float GetHorizontal()
    {
        bool leftButtonPressed = left.action.IsPressed();
        bool rightButtonPressed = right.action.IsPressed();

        bool bothButtonsPressed = leftButtonPressed && rightButtonPressed;
        bool noButtonsPressed = !leftButtonPressed && !rightButtonPressed;

        float input = 0;

        if (noButtonsPressed || bothButtonsPressed)
        {
            input = 0;
        }
        else if (leftButtonPressed)
        {
            input = -1;
        }
        else if (rightButtonPressed)
        {
            input = 1;
        }

        return  input;
    }

    private void Awake()
    {
        left.action.Enable();
        right.action.Enable();
    }
}
