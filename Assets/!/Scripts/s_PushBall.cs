using System.Collections;
using UnityEngine;

// Βάλε αυτό το script πάνω στο prefab της μπάλας.
// Η μπάλα κινείται οριζόντια (αριστερά ή δεξιά) και αν χτυπήσει τον παίκτη,
// ΔΕΝ τον σκοτώνει - απλά τον σπρώχνει προς την κατεύθυνση που πηγαίνει.
// Η μπάλα χρειάζεται: Circle Collider 2D με τικ στο "Is Trigger"
// και Rigidbody 2D σε "Kinematic".
public class PushBall : MonoBehaviour
{
    // Πόσο γρήγορα κινείται η μπάλα
    public float speed = 6f;

    // Πόσο δυνατά σπρώχνει τον παίκτη
    public float pushStrength = 12f;

    // Πόση ώρα κρατάει το σπρώξιμο (σε δευτερόλεπτα)
    public float pushTime = 0.3f;

    // Πόσο μακριά από το κέντρο εξαφανίζεται (λίγο έξω από την οθόνη)
    public float destroyDistance = 14f;

    // Προς τα πού πάει: 1 = δεξιά, -1 = αριστερά (το ορίζει ο BallLauncher)
    [HideInInspector] public float direction = 1f;

    // Για να μη σπρώξει τον παίκτη 2 φορές
    private bool hasHit = false;

    void Update()
    {
        // Κίνησε τη μπάλα οριζόντια
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0f, 0f);

        // Αν βγήκε από την οθόνη, σβήσ' την
        if (Mathf.Abs(transform.position.x) > destroyDistance)
        {
            Destroy(gameObject);
        }
    }

    // Τρέχει όταν κάτι μπει μέσα στη μπάλα (επειδή είναι Trigger)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        // Έλεγξε αν είναι ο παίκτης (το κομμάτι ή ο "γονιός" του έχει Tag "Player")
        bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
        if (!isPlayer) return;

        hasHit = true;

        // Βρες ΟΛΑ τα Rigidbody 2D του παίκτη (ουρά + σώμα)
        Rigidbody2D[] playerBodies = other.transform.root.GetComponentsInChildren<Rigidbody2D>();

        // Ξεκίνα το σπρώξιμο
        StartCoroutine(Push(playerBodies));

        // Κρύψε τη μπάλα (τη σβήνουμε όταν τελειώσει το σπρώξιμο)
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }

    IEnumerator Push(Rigidbody2D[] bodies)
    {
        float timer = 0f;

        while (timer < pushTime)
        {
            // Περίμενε το επόμενο physics frame
            yield return new WaitForFixedUpdate();

            // Το σπρώξιμο ξεκινάει δυνατό και σιγά-σιγά σβήνει
            float strength = pushStrength * (1f - timer / pushTime);
            Vector2 move = new Vector2(direction * strength * Time.fixedDeltaTime, 0f);

            // Μετακίνησε ΟΛΑ τα κομμάτια του παίκτη το ίδιο, ώστε να μη "σπάσει" το ελατήριο
            foreach (Rigidbody2D rb in bodies)
            {
                if (rb != null) rb.position += move;
            }

            timer += Time.fixedDeltaTime;
        }

        // Τέλος σπρωξίματος - σβήσε τη μπάλα
        Destroy(gameObject);
    }
}
