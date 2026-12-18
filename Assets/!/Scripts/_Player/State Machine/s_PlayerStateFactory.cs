public class PlayerStateFactory
{
    protected PlayerStateMachine context;

    public PlayerStateFactory(PlayerStateMachine currentContext)
    {
        context = currentContext;
    }
    public PlayerBaseState Grounded => new PlayerGroundedState(context, this);
    public PlayerBaseState Airborne => new PlayerAirborneState(context, this);
    public PlayerBaseState Dead => new PlayerDeadState(context, this);
}