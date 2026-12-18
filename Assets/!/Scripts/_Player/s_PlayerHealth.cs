using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Range(1, 1)]
    [SerializeField] private int maxHealth = 1;

    public int Current { get; private set; }
    public int Max { get => maxHealth; }

    public void TakeDamage(int damage)
    {
        Current -= damage;
        Mathf.Clamp(Current, 0, maxHealth);

        if (Current == 0)
        {
            PlayerEvents.RaiseDied();
        }
    }

    private void Awake()
    {
        Current = maxHealth;
    }
}
