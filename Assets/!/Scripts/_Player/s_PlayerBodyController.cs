using System.Collections;
using UnityEngine;

public class PlayerBodyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Player player;
    [Space()]
    [SerializeField] Rigidbody2D rootRigidbody;
    [SerializeField] Rigidbody2D headRigidbody;
    [SerializeField] SpringJoint2D springJoint;
    [Header("Grounded tag")]
    [SerializeField] private string groundedTag = "grounded";

    [Header("Timing and input")]
    [Tooltip("For how long should the spring joint relax before stiffening?")]
    [SerializeField] private float relaxDuration = 1f;
    [Tooltip("How much does player input influence head position sideways?")]
    [SerializeField] private float inputSensitivity = 7.5f;
    [SerializeField] private float jumpInterval = 5f;

    [Header("Spring Mechanics")]
    [Space()]
    [Tooltip("The stiffness of the spring when preparing a jump")]
    [SerializeField] private float relaxedFrequency = 1f;
    [Tooltip("The stiffness of the spring when extending during a jump")]
    [SerializeField] private float stiffFrequency = 10f;
    [SerializeField] private float relaxedLength = 1f;
    [SerializeField] private float stiffLength = 1.5f;

    [Header("Mass - affects jump height")]
    [SerializeField] private float bodyMass = 1f;
    [SerializeField] private float headMass = 1f;

    [Header("Gravity scale - how fast the body part accelerates downwards")]
    [SerializeField] private float bodyGravity = 1f;
    [SerializeField] private float headGravity = 1f;
    [SerializeField] private float relaxedBodyGravity = 2f;
    [SerializeField] private float relaxedHeadGravity = 2f;

    [Header("Automatic balance correction")]
    [SerializeField] private float headCorrectionForceMax = 3f;

    private static WaitForSeconds waitForSecondsRelax, waitForSecondsJump;

    public Rigidbody2D RootRigidbody { get => rootRigidbody; }
    public Rigidbody2D HeadRigidbody { get => headRigidbody; }

    public void Jump()
    {
        StartCoroutine(JumpRoutine());
    }

    /// <param name="input">A value between -1 and 1</param>
    public void Tilt(float input)
    {
        Vector3 tiltForce = CalculatePerpendicularForce(input, inputSensitivity);
        ApplyForce(tiltForce, ForceMode2D.Impulse);
    }

    public void AutoBalance()
    {
        Vector3 upRelative = UpDirectionRelative();
        float angleDifference = Vector3.SignedAngle(Vector3.up, upRelative, Vector3.forward);

        float min = -90;
        float max = 90;

        float t = Mathf.InverseLerp(min, max, angleDifference) * 2 - 1;

        Vector3 tiltCorrectionForce = CalculatePerpendicularForce(t, headCorrectionForceMax);

        Vector3 perpendicular = Vector3.Cross(upRelative, Vector3.forward);
        Vector3 cardinalHeadVelocity = Vector3.Project(headRigidbody.linearVelocity, perpendicular);

        float compensationFactor = Mathf.Lerp(0f, 1.5f, Mathf.Abs(t));

        ApplyForce(tiltCorrectionForce - cardinalHeadVelocity * compensationFactor, ForceMode2D.Force);
    }

    private void Awake()
    {
        waitForSecondsRelax ??= new(relaxDuration);
        waitForSecondsJump ??= new(jumpInterval);

        StartCoroutine(JumpPeriodicallyRoutine());
    }

    private void OnValidate()
    {
        rootRigidbody.mass = bodyMass;
        headRigidbody.mass = headMass;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(groundedTag))
        {
            return;
        }

        PlayerEvents.RaiseCollidedWithGround();
    }

    private Vector3 CalculatePerpendicularForce(float tiltInput, float forceMagnitude)
    {
        Vector3 direction = UpDirectionRelative();
        Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward);

        return perpendicular * forceMagnitude * tiltInput;
    }

    private Vector3 UpDirectionRelative()
    {
        return (headRigidbody.transform.position - rootRigidbody.transform.position).normalized;
    }

    private void ApplyForce(Vector3 tiltForce, ForceMode2D forceMode)
    {
        headRigidbody.AddForce(tiltForce, forceMode);
        rootRigidbody.AddForce(-tiltForce, forceMode);
    }

    private IEnumerator JumpRoutine()
    {
        springJoint.frequency = relaxedFrequency;
        springJoint.distance = relaxedLength;

        headRigidbody.gravityScale = relaxedHeadGravity;
        rootRigidbody.gravityScale = relaxedBodyGravity;
        
        yield return waitForSecondsRelax;
        
        springJoint.frequency = stiffFrequency;
        springJoint.distance = stiffLength;

        headRigidbody.gravityScale = headGravity;
        rootRigidbody.gravityScale = bodyGravity;
    }

    private IEnumerator JumpPeriodicallyRoutine()
    {
        while (true)
        {
            StartCoroutine(JumpRoutine());
            yield return waitForSecondsJump;
        }
    }
}
