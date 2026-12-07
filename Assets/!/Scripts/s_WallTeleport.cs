using System.Collections;
using UnityEngine;

public class s_WallTeleport : MonoBehaviour
{
    private Transform leftWall;
    private Transform rightWall;
    private void Awake()
    {
        leftWall = GameObject.FindWithTag("left wall").GetComponent<Transform>();
        rightWall = GameObject.FindWithTag("right wall").GetComponent<Transform>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("left wall"))
        {
            transform.position = new Vector3(rightWall.position.x - 1, transform.position.y, transform.position.z);
        }
        else if (collision.gameObject.CompareTag("right wall"))
        {
            transform.position = new Vector3(leftWall.position.x + 1, transform.position.y, transform.position.z);
        }
    }
}
