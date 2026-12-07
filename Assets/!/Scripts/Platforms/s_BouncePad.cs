using System.Collections;
using UnityEngine;
public class BouncePad : MonoBehaviour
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

        // when the player is above the bounce pad, bounce him up
        float playerBottom = collision.collider.bounds.min.y;
        float platformTop = myCollider.bounds.max.y;

        if (playerBottom >= platformTop - 0.1f)
        {
            StartCoroutine(Bounce(player));
        }
    }

    IEnumerator Bounce(PlayerPhysicsController player)
    {
        // wait for a physics frame, so our bounce happens AFTER the normal one
        yield return new WaitForFixedUpdate();

        // if we only bounced one, the spring would pull it back and the jump "would be lost".
        Rigidbody2D tail = player.RootRigidbody;
        Rigidbody2D body = player.HeadRigidbody;

        tail.linearVelocity = new Vector2(tail.linearVelocity.x, bounceForce);
        body.linearVelocity = new Vector2(body.linearVelocity.x, bounceForce);
    }
}
