using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadlyPlatform : MonoBehaviour
{
    private Collider2D myCollider;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        bool isPlayer = collision.gameObject.CompareTag("Player")
                     || collision.transform.root.CompareTag("Player");

        if (!isPlayer) return;

        // player's feet (the lowest point of the player's collider)
        float playerBottom = collision.collider.bounds.min.y;

        // the top side of the platform
        float platformTop = myCollider.bounds.max.y;

        if (playerBottom >= platformTop - 0.1f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
