using System.Collections;
using UnityEngine;
public class s_BouncePad : MonoBehaviour
{
    public float bounceForce = 18f;

    private Collider2D myCollider;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerPhysicsController player = collision.gameObject.GetComponentInParent<PlayerPhysicsController>();

        if (player == null) return;

        
        float playerBottom = collision.collider.bounds.min.y;
        float platformTop = myCollider.bounds.max.y;

        if (playerBottom >= platformTop - 0.1f)
        {
            StartCoroutine(Bounce(player));
        }
    }

    IEnumerator Bounce(PlayerPhysicsController player)
    {
        
        yield return new WaitForSeconds(0.15f);

        Rigidbody2D tail = player.RootRigidbody;
        Rigidbody2D body = player.HeadRigidbody;

        tail.linearVelocity = new Vector2(tail.linearVelocity.x, bounceForce);
        body.linearVelocity = new Vector2(body.linearVelocity.x, bounceForce);
    }
}
