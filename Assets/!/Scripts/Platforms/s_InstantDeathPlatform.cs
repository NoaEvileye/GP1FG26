using UnityEngine;

public class InstantDeathPlatform : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerEvents.RaiseDeathSequenceOver();
    }
}
