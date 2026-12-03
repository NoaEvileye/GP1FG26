    public abstract class PlayerBaseState
    {
        protected PlayerStateMachine Context { get => ctx; }
        protected PlayerStateFactory Factory { get => factory; }

        protected PlayerStateMachine ctx;
        protected PlayerStateFactory factory;

        public PlayerBaseState(PlayerStateMachine currentContext, PlayerStateFactory stateFactory)
        {
            ctx = currentContext;
            factory = stateFactory;
        }

        protected void SwitchState(PlayerBaseState newState)
        {
            ExitState();
            newState.EnterState();

            Context.CurrentState = newState;
        }

        public abstract void EnterState();
        public abstract void ExitState();
        public abstract void UpdateState();
        public abstract void CheckSwitchStates();
    }