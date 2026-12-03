using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] Player player;
    [Space()]
    [SerializeField] InputActionReference left;
    [SerializeField] InputActionReference right;

    public InputAction Left { get => left.action; }
    public InputAction Right { get => right.action; }

    private void Awake()
    {

    }
}
