
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGroundedState : PlayerBaseState
{
    public PlayerGroundedState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory) :base(currentContext, stateFactory)
    {
        // Initialization logic.
    }

    public override void UpdateState()
    {
        CheckSwitchStates();

        float moveInputX = Context.Input.GetHorizontal();
        Context.Controller.Tilt(moveInputX);

        if (!jumpInitiated && Context.Controller.GroundedDuration >= Context.Controller.GroundedMaxDuration)
        {
            Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Extending);
            Context.Controller.Jump();

            jumpInitiated = true;
        }
    }

    public override void EnterState()
    {
        if (Context.DebugEnterState)
        {
            Debug.Log($"The player entered <color=yellow>{nameof(PlayerGroundedState)}</color>");
        }

        jumpInitiated = false;
        Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Bracing);
    }

    public override void ExitState()
    {

    }

    public override void CheckSwitchStates()
    {
        if (Context.Controller.GroundedDuration <= 0f)
        {
            SwitchState(Factory.Airborne);
        }
    }

    private bool jumpInitiated;
}
