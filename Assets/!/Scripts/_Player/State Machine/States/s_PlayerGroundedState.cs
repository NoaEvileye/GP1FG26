
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGroundedState : PlayerBaseState
{
    private InputAction left;
    private InputAction right;

    public PlayerGroundedState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory) :base(currentContext, stateFactory)
    {
        // Initialization logic.
        left = Context.PlayerInput.Left;
        right = Context.PlayerInput.Right;
    }

    public override void UpdateState()
    {
        CheckSwitchStates();
        Context.BodyController.AutoBalance();
    }

    public override void EnterState()
    {
        Debug.Log($"The player entered <color=yellow>{nameof(PlayerGroundedState)}</color>");

        left.Enable();
        right.Enable();
        
        left.performed += OnLeftActionPerformed;
        right.performed += OnRightActionPerformed;
    }

    public override void ExitState()
    {
        left.performed -= OnLeftActionPerformed;
        right.performed -= OnRightActionPerformed;
    }

    public override void CheckSwitchStates()
    {

    }

    private void OnLeftActionPerformed(InputAction.CallbackContext c)
    {
        Context.BodyController.Tilt(-1);
    }

    private void OnRightActionPerformed(InputAction.CallbackContext c)
    {
        Context.BodyController.Tilt(1);
    }
}