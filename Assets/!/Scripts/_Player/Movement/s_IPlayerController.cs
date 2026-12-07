using UnityEngine;

public interface IPlayerController
{
    public ControllerGravitySettings GravitySettings { get; }
    public Rigidbody2D RootRigidbody { get; }
    public Collider2D RootCollider { get; }
    public float GroundedDuration { get; }
    public float GroundedMaxDuration { get; }

    public void MoveHorizontal(float input);
    public void Jump();
    public void Tilt(float input);
    public void Relax();

    public void SetGravity(ControllerGravitySettings.SettingSection section);
}
