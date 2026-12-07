using UnityEngine;

public class PlayerDoodleController : MonoBehaviour, IPlayerController
{
    [Header("Settings")]
    [SerializeField] private float touchGroundDuration = .15f;
    [SerializeField] private float horizontalMoveSpeed;
    [SerializeField] private float jumpForce;

    [Space]
    [SerializeField] ControllerGravitySettings gravitySettings;

    [Header("References")]
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Collider2D collider;



    #region GETTERS & SETTERS
    public Rigidbody2D RootRigidbody { get => body; }
    public Collider2D RootCollider { get => collider; }

    public float GroundedDuration { get => groundedDuration; }
    public float GroundedMaxDuration { get => touchGroundDuration; }
    public float GravityMultiplier { set => body.gravityScale = value; }

    public ControllerGravitySettings GravitySettings { get => gravitySettings;}

    #endregion


    #region PUBLIC METHODS
    public void Tilt(float input)
    {
        TranslateX(input);
    }

    public void MoveHorizontal(float input)
    {
        TranslateX(input);
    }

    private void TranslateX(float input)
    {
        if (input < 0)
        {
            transform.Translate(input*Time.deltaTime*horizontalMoveSpeed, 0, 0);
        }
        if (input > 0)
        {
            transform.Translate(input*Time.deltaTime* horizontalMoveSpeed, 0, 0);
        }
    }

    public void Jump()
    {
        body.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
    }

    public void SetGravity(ControllerGravitySettings.SettingSection section)
    {
        var setting = PlayerControllerUtils.GetGravitySetting(this, section);

        body.gravityScale = setting.RootGravity;
    }

    public void Relax(){}

    #endregion


    #region PRIVATE VARIABLES
    private float groundedDuration;

    #endregion


    #region MONOBEHVAIOR LIFECYCLE
    private void Awake()
    {
        groundedDuration = 0;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("ground") || !PlayerControllerUtils.IsPlatformCleared(this, collision.collider))
        {
            return;
        }

        groundedDuration += Time.deltaTime;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("ground"))
        {
            return;
        }

        groundedDuration = 0;
    }
    #endregion
}
