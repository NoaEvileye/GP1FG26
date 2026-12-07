using UnityEngine;

public class BreakingPlatform : MonoBehaviour
{
    public float breakTime = 0.4f;

    private Collider2D myCollider;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        float playerBottom = collision.collider.bounds.min.y;

        float platformTop = myCollider.bounds.max.y;

        if (playerBottom >= platformTop - 0.1f)
        {
            Destroy(gameObject, breakTime);
        }
    }
}
