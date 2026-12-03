using UnityEngine;

public class Follow : MonoBehaviour
{
    private Quaternion lockedRotation;

    void Start() { lockedRotation = transform.rotation; }
    void Update() { transform.rotation = lockedRotation; }

}
