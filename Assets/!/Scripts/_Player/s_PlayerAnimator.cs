using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Animator tailAnimator;
    [SerializeField] Animator upperBodyAnimator;

    [SerializeField] public TailTransform tailTransform;

    public float Axis { get; private set; } = 0;

    public void SetIsDead()
    {
        tailAnimator.SetBool("IsDead", true);
        upperBodyAnimator.SetBool("IsDead", true);
    }

    public void SetDoBrace(bool doBrace)
    {
        tailAnimator.SetBool(DoBraceHash, doBrace);
    }

    public void SetDoExtend(bool doExtend)
    {
        tailAnimator.SetBool(DoExtendHash, doExtend);
    }

    public void SetAxis(float inputX)
    {
        upperBodyAnimator.SetFloat(AxisHash, inputX);
        if (inputX != 0)
        {
            Axis = inputX;
        }
    }

    public void AnimateTailTransform()
    {
        if (!tailTransform.animateTailRotate)
        {
            return;
        }

        Vector3 bodyTailOffset = tailTransform.tailTarget.position - tailTransform.tailOrigin.position;
        SetTailRotation(bodyTailOffset);
        SetTailScale(bodyTailOffset);
    }

    private void SetTailRotation(Vector3 bodyTailOffset)
    {
        float angleDegrees = Vector3.SignedAngle(Vector3.up, bodyTailOffset, Vector3.forward);

        tailTransform.tailOrigin.rotation = Quaternion.Euler(0, 0, angleDegrees);
    }

    private void SetTailScale(Vector3 bodyTailOffset)
    {
        float t = Mathf.InverseLerp(minHeadTailDistance, maxHeadTailDistance, bodyTailOffset.magnitude);
        float newScale = Mathf.Lerp(1, tailTransform.maxStretchLength, t);

        tailTransform.tailOrigin.localScale = new Vector3(1, newScale, 1);
    }
    
    public float minHeadTailDistance, maxHeadTailDistance;

    private static readonly int DoBraceHash = Animator.StringToHash("DoBrace");
    private static readonly int DoExtendHash = Animator.StringToHash("DoExtend");
    private static readonly int AxisHash = Animator.StringToHash("Axis");

    private void Awake()
    {
        minHeadTailDistance = tailTransform.physicsController.SpringLength.relaxed;
        maxHeadTailDistance = tailTransform.physicsController.SpringLength.stiff;
    }

    private void FixedUpdate()
    {
        AnimateTailTransform();
    }

    [System.Serializable]
    public class TailTransform
    {
        [Space]
        public bool animateTailRotate;

        [Space]
        public float maxStretchLength = 1.75f;

        [Header("References")]
        public Transform tailOrigin;
        public Transform tailTarget;
        public PlayerPhysicsController physicsController;
    }
}
