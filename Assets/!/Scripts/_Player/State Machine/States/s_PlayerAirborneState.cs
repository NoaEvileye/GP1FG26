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
        /*if(moveInputX > 0)
        {
            if (!Context.RightSound.isPlaying)
            {
                Context.RightSound.Play();
            }
        }
        else if(moveInputX < 0)
        {
            if (!Context.LeftSound.isPlaying)
            {
                Context.LeftSound.Play();
            }
        }*/



        Context.Animator.SetAxis(moveInputX);

        float linearVelocityY = Context.Controller.RootRigidbody.linearVelocityY;


        if (Context.Controller is PlayerPhysicsController)
        {
            if (linearVelocityY <= 0)
            {
                float moveT = Mathf.InverseLerp(0, -40, linearVelocityY);
                moveInputX = moveInputX * Mathf.Lerp(1f, .0f, moveT);
            }

            float t = Mathf.InverseLerp(-3, 5, linearVelocityY);
            Context.Controller.Tilt(Mathf.Lerp(-moveInputX * (4f/5f), moveInputX * (3f/5f), t));
        }

        Context.Controller.MoveHorizontal(moveInputX);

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

        Context.Animator.SetDoBrace(false);
    }

    public override void ExitState()
    {

    }

    public override void CheckSwitchStates()
    {
        if (Context.IsPlayerDead)
        {
            SwitchState(Factory.Dead);
        }

        if (Context.Controller.GroundedDuration > 0.0125 && Context.Controller.RootRigidbody.linearVelocityY <= 0)
        {
            SwitchState(Factory.Grounded);
        }
    }

    private bool apexReached = false;
}
