using UnityEngine;

public class PlayerAirborneState : PlayerBaseState
{
    public PlayerAirborneState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory) :base(currentContext, stateFactory)
    {
        // Initialization logic.
    }

    public override void UpdateState()
    {
        CheckSwitchStates();

        float moveInputX = Context.Input.GetHorizontal();
        Context.Controller.MoveHorizontal(moveInputX);

        float linearVelocityY = Context.Controller.RootRigidbody.linearVelocityY;

        if (Context.Controller is PlayerPhysicsController)
        {
            float t = Mathf.InverseLerp(-3, 5, linearVelocityY);
            Context.Controller.Tilt(Mathf.Lerp(-moveInputX * (4f/5f), moveInputX * (3f/5f), t));
        }

        if (!apexReached && linearVelocityY < 0)
        {
            apexReached = true;

            Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Descending);
        }
    }

    public override void EnterState()
    {
        if (Context.DebugEnterState)
        {
            Debug.Log($"The player entered <color=yellow>{nameof(PlayerAirborneState)}</color>");
        }
        apexReached = false;

        Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Ascending);
        Context.Controller.Relax();
    }

    public override void ExitState()
    {

    }

    public override void CheckSwitchStates()
    {
        if (Context.Controller.GroundedDuration > 0.0125)
        {
            SwitchState(Factory.Grounded);
        }
    }

    private bool apexReached = false;
}
