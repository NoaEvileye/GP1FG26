
using UnityEngine;

public class PlayerPhysicsController : MonoBehaviour, IPlayerController
{
    [Header("Settings")]
    [SerializeField] private float touchGroundDuration = .15f;
    [SerializeField] float horizontalMoveSpeed = 7.5f;

    [Space()]
    [Range(1, 45)]
    [SerializeField] private int tiltAngle = 20;
    [SerializeField] private float tiltSpeed = 180f;
    [SerializeField] private float maxVelocity = 45f;

    [Space()]
    [SerializeField] private AdvancedSettings advancedSettings;

    [Header("References")]
    [SerializeField] private Rigidbody2D tailRigidbody;
    [SerializeField] private Rigidbody2D upperBodyRigidbody;
    [SerializeField] private Collider2D tailCollider;
    [SerializeField] private SpringJoint2D springJoint;

    [Space()]
    [SerializeField] private bool debug;


    #region GETTERS & SETTERS
    public Rigidbody2D RootRigidbody { get => tailRigidbody; }
    public Rigidbody2D HeadRigidbody { get => upperBodyRigidbody; }
    public Collider2D RootCollider { get => tailCollider; }

    public float GroundedDuration { get => groundedDuration; }
    public float GroundedMaxDuration { get => touchGroundDuration; }
    public ControllerGravitySettings GravitySettings { get => advancedSettings.gravitySettings; }

    public SpringLengthData SpringLength { get => new(advancedSettings.relaxedLength, advancedSettings.stiffFrequency); }

    #endregion


    #region PUBLIC METHODS
    public void Jump()
    {
        springJoint.frequency = advancedSettings.stiffFrequency;

        float angle = Vector2.SignedAngle(Vector2.up, upperBodyRigidbody.position - tailRigidbody.position);
        float angleRadians = angle * Mathf.Deg2Rad;

        float x = advancedSettings.stiffLength * Mathf.Sin(angleRadians);
        float y = advancedSettings.stiffLength;

        //springJoint.distance = new Vector2(x, y).magnitude;
        springJoint.distance = advancedSettings.stiffLength;
    }

    public void Relax()
    {
        float minFrequency = advancedSettings.relaxedMinFrequency;
        float maxFrequency = advancedSettings.relaxedMaxFrequency;

        float t = Mathf.InverseLerp(0, -40, upperBodyRigidbody.linearVelocityY);

        springJoint.frequency = Mathf.Lerp(minFrequency, maxFrequency, t*t);
        springJoint.distance = advancedSettings.relaxedLength;
    }

    public void Tilt(float input)
    {
        currentTargetAngle = -tiltAngle * input;
    }

    public void MoveHorizontal(float input)
    {
        currentHorizontalComposant = input * horizontalMoveSpeed;
    }

    public void SetGravity(ControllerGravitySettings.SettingSection section)
    {
        var setting = PlayerControllerUtils.GetGravitySetting(this, section);

        tailRigidbody.gravityScale = setting.RootGravity;
        upperBodyRigidbody.gravityScale = setting.UpperBodyGravity;
    }
    #endregion


    #region PRIVATE VARIABLES
    private float groundedDuration;
    private float currentTargetAngle;
    private float currentHorizontalComposant;

    #endregion


    #region MONOBEHAVIOR LIFECYCLE
    private void Awake()
    {
        groundedDuration = 0f;
    }

    private void FixedUpdate()
    {
        MoveHeadTowardsAngle(currentTargetAngle);
        RootRigidbody.linearVelocity = new 
        (
            Mathf.Lerp(currentHorizontalComposant, RootRigidbody.linearVelocityX, .125f), 
            Mathf.Clamp(RootRigidbody.linearVelocityY, -maxVelocity, maxVelocity)
        );
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("ground") || !PlayerControllerUtils.IsPlatformCleared(this, collision.collider))
        {
            return;
        }

        groundedDuration += Time.fixedDeltaTime;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("ground"))
        {
            return;
        }

        groundedDuration = 0f;
    }

    private void OnValidate()
    {
        if (tailRigidbody == null || upperBodyRigidbody == null)
        {
            return;
        }

        tailRigidbody.mass = advancedSettings.tailMass;
        upperBodyRigidbody.mass = advancedSettings.upperBodyMass;
    }
    #endregion


    #region PRIVATE METHODS
    private void MoveHeadTowardsAngle(float targetAngle)
    {
        Vector2 upperbodyOffset = upperBodyRigidbody.position - tailRigidbody.position;

        Vector2 direction = upperbodyOffset.normalized;

        float currentAngle = Vector2.SignedAngle(Vector2.up, direction);
        float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);

        float angularVelocity = CalculateAngularVelocity();
        float correction = angleDifference * tiltSpeed - angularVelocity * advancedSettings.rotationDamping;

        float effectiveInertia = 1f / upperBodyRigidbody.mass + 1f / tailRigidbody.mass;
        float effectiveMass = 1f / effectiveInertia;

        float torque = correction * Mathf.Deg2Rad * effectiveMass * upperbodyOffset.sqrMagnitude;

        Vector2 tangent = new(-direction.y, direction.x);
        Vector2 force = tangent * torque;

        ApplyForce(force, ForceMode2D.Force);

        if (debug)
        {
            Debug.Log(
                $"Current angle: {currentAngle}\n" +
                $"Target angle: {targetAngle}\n" +
                $"Angle difference: {angleDifference}\n" +
                $"Angular velocity: {angularVelocity}\n" +
                $"Correction: {correction}"
            );
        }
    }

    private float CalculateAngularVelocity()
    {
        Vector2 upperbodyOffset = upperBodyRigidbody.position - tailRigidbody.position;
        Vector2 relativeVelocity = upperBodyRigidbody.linearVelocity - tailRigidbody.linearVelocity;

        float crossProduct = upperbodyOffset.x * relativeVelocity.y - upperbodyOffset.y * relativeVelocity.x;

        return crossProduct / upperbodyOffset.sqrMagnitude * Mathf.Rad2Deg;
    }

    private void ApplyForce(Vector2 force, ForceMode2D forceMode)
    {
        upperBodyRigidbody.AddForce(force, forceMode);
        tailRigidbody.AddForce(-force, forceMode);
    }
    #endregion


    #region TYPES
    [System.Serializable]
    public class AdvancedSettings
    {
        [Header("Mass")]
        public float tailMass = 1f;
        public float upperBodyMass = 1.5f;

        [Header("Spring Mechanics")]
        public float relaxedMinFrequency = 3f;
        public float relaxedMaxFrequency = 6f;
        public float stiffFrequency = 20f;
        public float relaxedLength = 2f;
        public float stiffLength = 3f;

        [Header("Tilt")]
        public float rotationDamping = 15f;

        [Space]
        public ControllerGravitySettings gravitySettings;
    }

    public class SpringLengthData
    {
        [Space]
        public float relaxed;
        public float stiff;

        public SpringLengthData(float relaxed, float stiff)
        {
            this.relaxed = relaxed;
            this.stiff = stiff;
        }
    }

    #endregion
}
