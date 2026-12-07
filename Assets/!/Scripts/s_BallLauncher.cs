using UnityEngine;

// Βάλε αυτό το script σε ένα άδειο object μέσα στο δωμάτιο (π.χ. "BallLauncher").
// Όταν ο παίκτης ανέβει πιο ψηλά από αυτό το object,
// ρίχνει 2 μπάλες: μία από αριστερά και μία από δεξιά, σε διαφορετικό ύψος.
// Ο παίκτης πρέπει να έχει Tag "Player".
public class BallLauncher : MonoBehaviour
{
    // Το prefab της μπάλας (με το PushBall script)
    public GameObject ballPrefab;

    // Από πόσο μακριά από το κέντρο ξεκινάνε (λίγο έξω από την οθόνη)
    public float startDistance = 12f;

    // Ύψος της μπάλας από ΑΡΙΣΤΕΡΑ (σε σχέση με αυτό το object)
    public float leftBallHeight = 2f;

    // Ύψος της μπάλας από ΔΕΞΙΑ (σε σχέση με αυτό το object)
    public float rightBallHeight = 5f;

    // Ο παίκτης
    private Transform player;

    // Για να ρίξει τις μπάλες μόνο μία φορά
    private bool hasLaunched = false;

    void Start()
    {
        // Βρες τον παίκτη από το Tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        // Αν δεν βρέθηκε παίκτης ή έχουμε ήδη ρίξει, μην κάνεις τίποτα
        if (player == null || hasLaunched) return;

        // Όταν ο παίκτης περάσει το ύψος αυτού του object...
        if (player.position.y > transform.position.y)
        {
            hasLaunched = true;

            // ...ρίξε μπάλα από ΑΡΙΣΤΕΡΑ που πάει προς τα ΔΕΞΙΑ
            SpawnBall(-startDistance, leftBallHeight, 1f);

            // ...και μπάλα από ΔΕΞΙΑ που πάει προς τα ΑΡΙΣΤΕΡΑ
            SpawnBall(startDistance, rightBallHeight, -1f);
        }
    }

    void SpawnBall(float x, float height, float direction)
    {
        // Η θέση της μπάλας (Z πάντα 0)
        Vector3 position = new Vector3(x, transform.position.y + height, 0f);

        // Φτιάξε τη μπάλα και πες της προς τα πού να πάει
        GameObject ball = Instantiate(ballPrefab, position, Quaternion.identity);
        ball.GetComponent<PushBall>().direction = direction;
    }

    // Δείχνει στο Scene view πού θα βγουν οι μπάλες (κόκκινες σφαίρες)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(new Vector3(-startDistance, transform.position.y + leftBallHeight, 0f), 0.5f);
        Gizmos.DrawWireSphere(new Vector3(startDistance, transform.position.y + rightBallHeight, 0f), 0.5f);
        Gizmos.DrawLine(new Vector3(-10f, transform.position.y, 0f), new Vector3(10f, transform.position.y, 0f));
    }
}
