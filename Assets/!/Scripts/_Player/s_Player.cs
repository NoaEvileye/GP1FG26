using UnityEngine;
using UnityEngine.Animations;

/// <summary>
/// This script bundles all different player components.
/// </summary>
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerHealth))]
public class Player : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private ControllerType controllerType;

    [Header("References")]
    [SerializeField] private PlayerDoodleController doodleController;
    [SerializeField] private PlayerPhysicsController physicsController;
    [Space()]
    [SerializeField] private PlayerAnimator doodleAnimator;
    [SerializeField] private PlayerAnimator physicsAnimator;
    [SerializeField] private PositionConstraint cameraTarget;

    public PlayerInput Input { get => input; }
    public PlayerHealth Health { get => health; }
    public bool IsDead { get => health.Current <= 0; }
    public s_lifeSaver Shield { get; set; }
    public PlayerLookDirection LookDirection { get => Animator.Axis > 0 ? PlayerLookDirection.right  : PlayerLookDirection.left; }

    public static ControllerType CurrentControllerType { get; set; }
    public IPlayerController Controller 
    {
        get 
        {
            return controllerType switch
            {
                ControllerType.Doodle => doodleController,
                ControllerType.Physics => physicsController,
                _ => null,
            };
        }
    }
    public PlayerAnimator Animator
    {
        get
        {
            return controllerType switch
            {
                ControllerType.Doodle => doodleAnimator,
                ControllerType.Physics => physicsAnimator,
                _ => null,
            };
        }
    }

    public void Kill()
    {
        if (Shield != null)
        {
            Shield.saveLife();
            return;
        }

        health.TakeDamage(health.Max);
    }

    private PlayerInput input;
    private PlayerHealth health;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        health = GetComponent<PlayerHealth>();

        DevTools.PlayerController.Set(controllerType);
        AssignController(CurrentControllerType);
    }

    private void OnValidate()
    {
        AssignController(controllerType);
    }

    private void AssignController(ControllerType controller)
    {
        if (doodleController == null || physicsController == null)
        {
            if (doodleController == null)
            {
                Debug.LogWarning($"<color=white>{nameof(doodleController)}</color> is not assigned in the inspector");
            }
            if (physicsController == null)
            {
                Debug.LogWarning($"<color=white>{nameof(physicsController)}</color> is not assigned in the inspector");
            }

            return;
        }

        var doodleTarget = cameraTarget.GetSource(0);
        var physicsTarget = cameraTarget.GetSource(1);

        switch (controller)
        {
            case ControllerType.Doodle:
                doodleController.gameObject.SetActive(true);
                physicsController.gameObject.SetActive(false);

                doodleTarget.weight = 1;
                physicsTarget.weight = 0;

                break;
            case ControllerType.Physics:
                physicsController.gameObject.SetActive(true);
                doodleController.gameObject.SetActive(false);

                doodleTarget.weight = 0;
                physicsTarget.weight = 1;

                break;
            default:
                return;
        }

        cameraTarget.SetSource(0, doodleTarget);
        cameraTarget.SetSource(1, physicsTarget);        
    }

    public enum ControllerType
    {
        Physics,
        Doodle,
    }
}

public enum PlayerLookDirection
{
    left,
    right,

}
