


using UnityEngine;

public class PlayerAirborneState : PlayerBaseState
{
    private bool groundedTimerOver;

    public PlayerAirborneState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory) :base(currentContext, stateFactory)
    {
        // Initialization logic.
    }

    public override void UpdateState()
    {
        CheckSwitchStates();
    }

    public override void EnterState()
    {
        Debug.Log($"The player entered <color=yellow>{nameof(PlayerAirborneState)}</color>");

        groundedTimerOver = false;
    }

    public override void ExitState()
    {
        
    }

    public override void CheckSwitchStates()
    {
        if (groundedTimerOver)
        {
            SwitchState(Factory.Grounded);
        }        
    }

    private void OnPlayerCollidedWithGround()
    {
        groundedTimerOver = true;
    }
}