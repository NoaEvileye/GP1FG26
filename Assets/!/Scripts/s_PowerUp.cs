using UnityEngine;
public class BalloonPowerUp : MonoBehaviour
{
    public float flySpeed = 15f;

    public float flyTime = 3f;

    // where the balloon should be positioned relative to the player
    public Vector3 offset = new Vector3(0f, 1.5f, 0f);

    
    private Rigidbody2D playerRb;

    private float timer;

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

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, flySpeed);

        timer -= Time.fixedDeltaTime;

        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
