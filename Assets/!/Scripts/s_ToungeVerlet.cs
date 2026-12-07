using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class s_ToungeVerlet : MonoBehaviour
{

    [SerializeField] private int _numOfRopeSegments = 50;
    [SerializeField] private float ropeSegmentLength = 0.225f;


    [SerializeField] private Vector2 gravityForce = new Vector2(0f, -2f);
    [SerializeField] private float dampingFactor = 0.98f;


    [SerializeField] private int numOfConstrainRuns = 50;

   private LineRenderer lineRenderer;
    private List<RopeSegment> _ropeSegments = new List<RopeSegment>();

    private Vector3 ropeStartPoint;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = _numOfRopeSegments;

        ropeStartPoint = GetMouseWorldPosition();

        for (int i = 0; i < _numOfRopeSegments; i++)
        {
            _ropeSegments.Add(new RopeSegment(ropeStartPoint));
            ropeStartPoint.y -= ropeSegmentLength;
        }
    }

    private void Update()
    {
        DrawRope();
    }

    private void FixedUpdate()
    {
        Simulate();

        for (int i = 0; i < numOfConstrainRuns; i++)
        {
            ApplyConstraints();
        }
    }

    private void DrawRope()
    {
        Vector3[] ropePositions = new Vector3[_numOfRopeSegments];
        for (int i = 0; i < _ropeSegments.Count; ++i)
        {
            ropePositions[i] = _ropeSegments[i].currentPosition;
        }

        lineRenderer.SetPositions(ropePositions);

    }

    private void Simulate()
    {
        for (int i = 0; i < _ropeSegments.Count; i++)
        {
            RopeSegment segment = _ropeSegments[i];
            Vector2 velocity = (segment.currentPosition - segment.oldPosition) * dampingFactor;

            segment.oldPosition = segment.currentPosition;
            segment.currentPosition += velocity;
            segment.currentPosition += gravityForce * Time.fixedDeltaTime;
            _ropeSegments[i] = segment;


        }
    }

    private void ApplyConstraints()
    {
        RopeSegment firstSegment = _ropeSegments[0];
        firstSegment.currentPosition = GetMouseWorldPosition();
        _ropeSegments[0] = firstSegment;

        for (int i = 0; i < _numOfRopeSegments -1; i++)
        {
            RopeSegment currentSeg = _ropeSegments[i];
            RopeSegment nextSeg = _ropeSegments[i + 1];

            float dist = (currentSeg.currentPosition - nextSeg.currentPosition).magnitude;
            float difference = (dist - ropeSegmentLength);

            Vector2 changeDir = currentSeg.currentPosition - nextSeg.currentPosition;
            Vector2 changeVector = changeDir.normalized * difference;

            if(i != 0)
            {
                currentSeg.currentPosition -= (changeVector * 0.5f);
                nextSeg.currentPosition += (changeVector * 0.5f);
            }
            else
            {
                nextSeg.currentPosition += changeVector;
            }

            _ropeSegments[i] = currentSeg;
            _ropeSegments[i + 1] = nextSeg;

        }
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();

        mousePosition.z = -Camera.main.transform.position.z;

        return Camera.main.ScreenToWorldPoint(mousePosition);
    }


    public struct RopeSegment
    {
        public Vector2 currentPosition;
        public Vector2 oldPosition;

        public RopeSegment(Vector2 pos)
        {
            currentPosition = pos;
            oldPosition = pos;
        }
    }
}
