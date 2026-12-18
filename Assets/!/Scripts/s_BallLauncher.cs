using UnityEngine;
public class s_BallLauncher : MonoBehaviour
{
    public GameObject ballPrefab;

    public float triggerDistance = 4f;

    public bool shootRight = true;

    private Transform player;

    private bool hasShot = false;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null || hasShot) return;

        float triggerHeight = transform.position.y - triggerDistance;

        if (player.position.y > triggerHeight)
        {
            hasShot = true;
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 position = new Vector3(transform.position.x, transform.position.y, 0f);
        GameObject ball = Instantiate(ballPrefab, position, Quaternion.identity);

        ball.GetComponent<s_PushBall>().direction = shootRight ? 1f : -1f;
    }

    void OnDrawGizmos()
    {
        float triggerHeight = transform.position.y - triggerDistance;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(-10f, triggerHeight, 0f), new Vector3(10f, triggerHeight, 0f));

        Gizmos.color = Color.yellow;
        float dir = shootRight ? 1f : -1f;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(dir * 2f, 0f, 0f));
    }
}
