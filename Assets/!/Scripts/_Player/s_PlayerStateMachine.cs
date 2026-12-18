using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerStateMachine : MonoBehaviour
{
    [Space()]
    [SerializeField] private bool debug;
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource hardJumpSound;
    [SerializeField] private AudioSource landSound;
    [SerializeField] private AudioSource leftSound;
    private bool leftPlayed;
    private bool rightPlayed;

    [SerializeField] private AudioSource rightSound;
    [SerializeField] private AudioSource deathSound;


    public PlayerInput Input { get => player.Input; }
    public PlayerAnimator Animator { get => player.Animator; }
    public IPlayerController Controller { get => player.Controller; }
    public bool IsPlayerDead { get => player.IsDead; }
    public AudioSource JumpSound { get => jumpSound; }
    public AudioSource HardJumpSound { get => hardJumpSound; }
    public AudioSource LandSound { get => landSound; }
    public AudioSource LeftSound { get => leftSound; }
    public bool LeftPlayed { get => leftPlayed; }
    public bool RightPlayed { get => rightPlayed; }
    public AudioSource RightSound { get => rightSound; }
    public AudioSource DeathSound { get => deathSound; }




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
