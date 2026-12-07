using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // Πόσο μακριά πάει η πλατφόρμα προς κάθε πλευρά
    public float distance = 3f;

    // Πόσο γρήγορα κινείται
    public float speed = 2f;

    // ΝΕΟ: αν είναι τσεκαρισμένο, κάθε πλατφόρμα έχει λίγο διαφορετική ταχύτητα
    public bool randomSpeed = true;

    // ΝΕΟ: πόσο μπορεί να διαφέρει η ταχύτητα (0.5 = από 1.5 έως 2.5 αν speed = 2)
    public float speedVariation = 0.5f;

    // Πού ξεκινάει η πλατφόρμα
    private Vector3 startPos;

    // ΝΕΟ: ένα τυχαίο "ξεκίνημα" για κάθε πλατφόρμα,
    // ώστε να μην κινούνται όλες μαζί την ίδια στιγμή
    private float randomStart;

    void Start()
    {
        // Αποθήκευσε τη θέση από την οποία ξεκινάει
        startPos = transform.position;

        // Διάλεξε τυχαίο σημείο της κίνησης για να ξεκινήσει
        // (6.28 = ένας ολόκληρος κύκλος της κίνησης)
        randomStart = Random.Range(0f, 6.28f);

        // Αν θέλουμε, άλλαξε λίγο και την ταχύτητα
        if (randomSpeed)
        {
            speed = speed + Random.Range(-speedVariation, speedVariation);
        }
    }

    void Update()
    {
        // Mathf.Sin δίνει έναν αριθμό που πάει ομαλά από -1 έως 1
        // Προσθέτουμε το randomStart ώστε κάθε πλατφόρμα να είναι σε άλλο σημείο της κίνησης
        float x = Mathf.Sin(Time.time * speed + randomStart) * distance;

        // Κίνησε την πλατφόρμα αριστερά/δεξιά από την αρχική της θέση
        transform.position = startPos + new Vector3(x, 0, 0);
    }
}
