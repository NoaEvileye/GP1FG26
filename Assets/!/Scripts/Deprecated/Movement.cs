using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    Rigidbody body;
    Transform position;
    public InputAction tiltAction;
    public float tiltSpeed;
    public float jump;
    private void Start()
    {
        body = GetComponent<Rigidbody>();
        position = GetComponent<Transform>();
        tiltAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        Vector2 moveValue = tiltAction.ReadValue<Vector2>();

        if (moveValue.x < 0)
        {
            transform.Rotate(new Vector3(0, 0, 1) * Time.deltaTime * tiltSpeed, Space.Self);
        }

        if (moveValue.x > 0)
        {
            transform.Rotate(new Vector3(0, 0, -1) * Time.deltaTime* tiltSpeed, Space.Self);
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        body.AddForce(position.up* jump, ForceMode.Impulse);
    }
}
