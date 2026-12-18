using DevTools;
using UnityEngine;

public class s_CloudSound : MonoBehaviour
{
    public AudioSource jumpfrom;
    public AudioSource landOn;
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && PlayerControllerUtils.IsPlatformCleared(collision.gameObject.GetComponent<Player>().Controller, gameObject.GetComponent<Collider2D>()))
        {
            jumpfrom.Play();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && PlayerControllerUtils.IsPlatformCleared(collision.gameObject.GetComponent<Player>().Controller, gameObject.GetComponent<Collider2D>()))
        {
            landOn.Play();
        }
    }
}
