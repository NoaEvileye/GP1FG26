using UnityEngine;

public class s_DeadlyPlatform : MonoBehaviour
{
    public GameObject explosionFX;

    public float fuseTime = 3f;
    public float killRadius = 2.5f;

    private Collider2D myCollider;
    private Transform player;
    private bool fuseStarted = false;

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (fuseStarted) return;

        bool isPlayer = collision.gameObject.CompareTag("Player")
                     || collision.transform.root.CompareTag("Player");

        if (!isPlayer) return;

        float playerBottom = collision.collider.bounds.min.y;
        float platformTop = myCollider.bounds.max.y;

        if (playerBottom >= platformTop - 0.1f)
        {
            fuseStarted = true;
            Animator anim = GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Break");
            player = collision.transform.root;

            AudioSource fuseSound = GetComponent<AudioSource>();
        if (fuseSound != null) fuseSound.Play();

            Invoke("Explode", fuseTime);
        }
    }

    void Explode()
    {
        Instantiate(explosionFX, transform.position, explosionFX.transform.rotation);

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = false;
        }
        myCollider.enabled = false;

        if (player != null && IsPlayerClose())
        {
           
            Die();
        }
        else
        {
            Destroy(gameObject, 2f);
        }
    }

    bool IsPlayerClose()
    {
        foreach (Rigidbody2D rb in player.GetComponentsInChildren<Rigidbody2D>())
        {
            if (Vector2.Distance(rb.position, transform.position) <= killRadius)
            {
                return true;
            }
        }
        return false;
    }

    private void Die()
    {
        Game.Player.Kill();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, killRadius);
    }
}
