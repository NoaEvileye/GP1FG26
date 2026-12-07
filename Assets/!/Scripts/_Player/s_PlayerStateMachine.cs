using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerStateMachine : MonoBehaviour
{
    [Space()]
    [SerializeField] private bool debug;

    public PlayerInput Input { get => player.Input; }
    public IPlayerController Controller { get => player.Controller; }

    public bool DebugEnterState { get => debug; }
    public float GroundedMaxDuration { get => Controller.GroundedMaxDuration; }
    public PlayerBaseState CurrentState { get => currentState; set => currentState = value; }

    private PlayerBaseState currentState;
    private PlayerStateFactory stateFactory;
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Start()
    {
        stateFactory = new(this);

        currentState = stateFactory.Grounded;
        currentState.EnterState();
    }

    private void FixedUpdate()
    {
        currentState.UpdateState();
    }
}
