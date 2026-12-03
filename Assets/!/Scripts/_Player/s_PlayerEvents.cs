using UnityEngine.Events;

public static class PlayerEvents
{
    public static UnityEvent CollidedWithGround { get; private set; } = new();

    public static void RaiseCollidedWithGround()
    {
        CollidedWithGround.Invoke();
    }
}