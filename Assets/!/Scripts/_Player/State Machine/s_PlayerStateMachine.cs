using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [SerializeField] private Player player;

    public PlayerInput PlayerInput { get => player.Input; }
    public PlayerBodyController BodyController { get => player.BodyController; }
    public PlayerBaseState CurrentState { get => currentState; set => currentState = value; }

    private PlayerBaseState currentState;
    private PlayerStateFactory stateFactory;

    private void Start()
    {
        stateFactory = new(this);

        currentState = stateFactory.Grounded;
        currentState.EnterState();
    }

    private void Update()
    {
        currentState.UpdateState();
    }
}
