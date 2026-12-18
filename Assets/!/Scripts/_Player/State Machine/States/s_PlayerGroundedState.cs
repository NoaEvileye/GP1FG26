
using UnityEngine;
using static PlayerAnimator;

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

        if (Context.Controller is PlayerPhysicsController controller)
        {
            float linearVelocityY = controller.HeadRigidbody.linearVelocityY;


            float t = Mathf.InverseLerp(0, 30, Mathf.Abs(controller.HeadRigidbody.linearVelocityY));
            moveInputX *= linearVelocityY < 0 
                ? Mathf.Lerp(1, .175f, t)
                : Mathf.Lerp(1, .65f, t);
            ;
        }
        Context.Controller.Tilt(moveInputX);
        Context.Animator.SetAxis(moveInputX);

        if (!jumpInitiated && Context.Controller.GroundedDuration >= Context.Controller.GroundedMaxDuration)
        {
            Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Extending);
            Context.Controller.Jump();


            Context.Animator.SetDoExtend(true);

            jumpInitiated = true;

            Vector3 bodyTailOffset = Context.Animator.tailTransform.tailTarget.position - Context.Animator.tailTransform.tailOrigin.position;
            float t = Mathf.InverseLerp(Context.Animator.minHeadTailDistance, Context.Animator.maxHeadTailDistance, bodyTailOffset.magnitude);

            if (bodyTailOffset.magnitude > 1.5f)
            {
                Context.HardJumpSound.Play();
            }
            else
            {
                Context.JumpSound.Play();
            }
        }
    }

    public override void EnterState()
    {
        Context.LandSound.Play();

        if (Context.DebugEnterState)
        {
            Debug.Log($"The player entered <color=yellow>{nameof(PlayerGroundedState)}</color>");
        }

        jumpInitiated = false;

        Context.Controller.SetGravity(ControllerGravitySettings.SettingSection.Bracing);

        Context.Animator.SetDoExtend(false);
        Context.Animator.SetDoBrace(true);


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

        if (Context.Controller.GroundedDuration <= 0f)
        {
            SwitchState(Factory.Airborne);
        }
    }

    private bool jumpInitiated;
}
