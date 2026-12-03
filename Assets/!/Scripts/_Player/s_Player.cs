using UnityEngine;

/// <summary>
/// This script bundles all different player components.
/// </summary>
public class Player : MonoBehaviour
{
    [Header("The main player component")]
    [SerializeField] private PlayerBodyController bodyController;
    [SerializeField] private PlayerInput input;
    [SerializeField] private PlayerAirControl airControl;

    public PlayerInput Input { get => input; }
    public PlayerBodyController BodyController { get => bodyController; }
    public PlayerAirControl AirControl { get => airControl; }

    private void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
}
