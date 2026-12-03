using System.Collections;
using UnityEngine;
public class BouncePad : MonoBehaviour
{
    // how powerfull is the jump
    public float bounceForce = 18f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           
            if (collision.transform.position.y > transform.position.y)
            {
                Rigidbody2D playerRb = collision.rigidbody;

                
                StartCoroutine(Bounce(playerRb));
            }
        }
    }

    IEnumerator Bounce(Rigidbody2D playerRb)
    {
        yield return new WaitForFixedUpdate();

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
    }
}
