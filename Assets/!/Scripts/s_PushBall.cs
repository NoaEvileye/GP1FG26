using System.Collections;
using UnityEngine;

public class s_PushBall : MonoBehaviour
{
    public float speed = 6f;

    public float pushStrength = 12f;

    public float pushTime = 0.3f;

    public float destroyDistance = 14f;
    [HideInInspector] public float direction = 1f;
    private bool hasHit = false;

    void Update()
    {
        
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0f, 0f);

        
        if (Mathf.Abs(transform.position.x) > destroyDistance)
        {
            Destroy(gameObject);
        }
    }

   
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

       
        bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
        if (!isPlayer) return;

        hasHit = true;
        Rigidbody2D[] playerBodies = other.transform.root.GetComponentsInChildren<Rigidbody2D>();

       
        StartCoroutine(Push(playerBodies));

        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }

    IEnumerator Push(Rigidbody2D[] bodies)
    {
        float timer = 0f;

        while (timer < pushTime)
        {
            
            yield return new WaitForFixedUpdate();

            float strength = pushStrength * (1f - timer / pushTime);
            Vector2 move = new Vector2(direction * strength * Time.fixedDeltaTime, 0f);

            foreach (Rigidbody2D rb in bodies)
            {
                if (rb != null) rb.position += move;
            }

            timer += Time.fixedDeltaTime;
        }

        Destroy(gameObject);
    }
}
