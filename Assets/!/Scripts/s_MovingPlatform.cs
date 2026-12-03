using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // How far the platform moves to each side
    public float distance = 3f;

    // How fast the platform moves
    public float speed = 2f;

    // Where the platform starts
    private Vector3 startPos;

    void Start()
    {
        // Save the starting position when the game begins
        startPos = transform.position;
    }

    void Update()
    {
        // Mathf.Sin gives a number that goes smoothly between -1 and 1 over time
        // We multiply it by distance so the platform goes from -distance to +distance
        float x = Mathf.Sin(Time.time * speed) * distance;

        // Move the platform left/right from its start position
        transform.position = startPos + new Vector3(x, 0, 0);
    }
}
