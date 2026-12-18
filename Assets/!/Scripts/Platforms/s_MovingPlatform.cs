using UnityEngine;

public class s_MovingPlatform : MonoBehaviour
{
    public float distance = 3f;

    public float speed = 2f;

    public bool randomSpeed = true;

    public float speedVariation = 0.5f;

    private Vector3 startPos;

    private float randomStart;

    void Start()
    {

        startPos = transform.position;

        randomStart = Random.Range(0f, 6.28f);

        if (randomSpeed)
        {
            speed = speed + Random.Range(-speedVariation, speedVariation);
        }
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed + randomStart) * distance;

        transform.position = startPos + new Vector3(x, 0, 0);
    }
}
