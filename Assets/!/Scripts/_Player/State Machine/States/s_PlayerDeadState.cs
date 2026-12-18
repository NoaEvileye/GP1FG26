
using UnityEngine;

public class PlayerDeadState : PlayerBaseState
{
    public PlayerDeadState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory) :base(currentContext, stateFactory)
    {
        // Initialization logic.
    }

    public override void UpdateState()
    {
        
    }

    public override void EnterState()
    {
        if (Context.DebugEnterState)
        {
            Debug.Log($"The player entered <color=yellow>{nameof(PlayerDeadState)}</color>");
        }

        Context.Controller.RootCollider.enabled = false;
    }

    public override void ExitState()
    {

    }

    public override void CheckSwitchStates()
    {

    }
}
