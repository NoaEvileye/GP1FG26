using System.Collections;
using UnityEngine;

public class s_WallTeleport : MonoBehaviour
{
    private Transform leftWall;
    private Transform rightWall;
    private Transform playerPos;
    private void Awake()
    {
        leftWall = GameObject.FindWithTag("left wall").GetComponent<Transform>();
        rightWall = GameObject.FindWithTag("right wall").GetComponent<Transform>();

        playerPos = GameObject.FindWithTag("Player").GetComponent<Transform>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (this.CompareTag("left wall"))
            {
                playerPos.position = new Vector3(rightWall.position.x - 2, playerPos.position.y, playerPos.position.z);
            }
            else if (this.CompareTag("right wall"))
            {
                playerPos.position = new Vector3(leftWall.position.x + 2, playerPos.position.y, playerPos.position.z);
            }
        }
    }
}
