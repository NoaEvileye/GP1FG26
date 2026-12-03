using UnityEngine;

public class BreakingPlatform : MonoBehaviour
{
    // How long before the platform disappears after you land on it
    public float breakTime = 0.2f;

    // This runs when something touches the platform
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the thing that touched us is the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Destroy this platform after breakTime seconds
            Destroy(gameObject, breakTime);
        }
    }
}
