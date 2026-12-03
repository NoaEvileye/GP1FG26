using UnityEngine;

// Place this script on the balloon.
// When the player touches it, the balloon "sticks" to them
// and lifts them quickly upward for a few seconds.
// The balloon needs a 2D collider with the "Is Trigger" box checked.
public class BalloonPowerUp : MonoBehaviour
{
    public float flySpeed = 15f;

    // how long the player can fly with the balloon before it disappears
    public float flyTime = 3f;

    // where the balloon should be positioned relative to the player
    public Vector3 offset = new Vector3(0f, 1.5f, 0f);

    
    private Rigidbody2D playerRb;

    // time left before the balloon disappears
    private float timer;

    // if the player is currently flying with the balloon
    private bool isFlying = false;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFlying && other.CompareTag("Player"))
        {
            isFlying = true;
            timer = flyTime;

            playerRb = other.attachedRigidbody;

            
            GetComponent<Collider2D>().enabled = false;

            
            transform.SetParent(playerRb.transform, true);
            transform.position = playerRb.transform.position + offset;
        }
    }

    void FixedUpdate()
    {

        if (!isFlying) return;

        // The speed left and right are the same as before, but the vertical speed is set to flySpeed
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, flySpeed);

        // Decrease the timer
        timer -= Time.fixedDeltaTime;

        // When the timer runs out, the balloon disappears
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
