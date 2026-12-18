using UnityEngine.Events;

public static class PlayerEvents
{
    public static UnityEvent Died { get; private set; } = new();
    public static UnityEvent DeathSequenceOver { get; private set; } = new();

    public static void RaiseDied()
    {
        Died?.Invoke();
    }

    public static void RaiseDeathSequenceOver()
    {
        DeathSequenceOver?.Invoke();
    }
}