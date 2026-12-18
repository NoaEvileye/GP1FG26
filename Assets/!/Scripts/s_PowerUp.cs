using UnityEngine;
public class s_PowerUp : MonoBehaviour
{
    public float flySpeed = 15f;
    public float flyTime = 3f;
    public Vector3 offset = new Vector3(0f, 1.5f, 0f);
    private Rigidbody2D playerRb;
    private float timer;
    private bool isFlying = false;
    private float currentSpeed;
    public float slowDownSpeed = 5f;
    private static bool playerHasPowerUp = false;
    public ParticleSystem pickupFX;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFlying && !playerHasPowerUp && other.CompareTag("Player"))
        {
            isFlying = true;
            playerHasPowerUp = true;
            if (pickupFX != null) pickupFX.Play();
            AudioSource pickupSound = GetComponent<AudioSource>();
            if (pickupSound != null) pickupSound.Play();
            timer = flyTime;

            playerRb = other.attachedRigidbody;
            currentSpeed = Mathf.Max(playerRb.linearVelocity.y, flySpeed);

            var statHandler = GameObject.FindWithTag("LevelGenerator");

            statHandler.GetComponent<s_scoreHandler>().addScoreItem(50);

            GetComponent<Collider2D>().enabled = false;

            
            transform.SetParent(playerRb.transform, true);
            transform.position = playerRb.transform.position + offset;
        }
    }

    void FixedUpdate()
    {

    if (!isFlying) return;

    currentSpeed = Mathf.MoveTowards(currentSpeed, flySpeed, slowDownSpeed * Time.fixedDeltaTime);

    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, currentSpeed);

    timer -= Time.fixedDeltaTime;

    if (timer <= 0f)
    {
        Destroy(gameObject);
    }
    }
    void OnDestroy()
{
    if (isFlying) playerHasPowerUp = false;
}
}
