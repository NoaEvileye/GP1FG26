using Unity.Mathematics;
using UnityEngine;

public class s_lifeSaver : MonoBehaviour
{

    [SerializeField] private GameObject plattformPrefab;
    private Rigidbody2D playerRb;
    private Player player;
    private bool shouldFly = false;
    private bool followPlayer = false;
    private float timer = 1.5f;

    public bool infiniteLifeSaver = false;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (shouldFly)
        {
            var playerPos = playerRb.transform.position;
            {
                var bubblePosition = new Vector3(playerPos.x, playerPos.y + 1, playerPos.z);
                transform.position = bubblePosition;

                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 8);
                timer -= Time.fixedDeltaTime;

                saveLife();
            }

            if(timer <= 0f) //&& !infiniteLifeSaver)
            {
                player.Shield = null;
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (followPlayer == false && other.CompareTag("Player"))
        {
            if (this.player == null)
            {
                this.player = Game.Player;
            }
            
            var statHandler = GameObject.FindWithTag("LevelGenerator");

            statHandler.GetComponent<s_scoreHandler>().addScoreItem(500);

            //Use this to check if the player already has a shield
            if (player.Shield == null)
            {
                playerRb = other.attachedRigidbody;

                player.Shield = this;
                
                transform.SetParent(playerRb.transform, true);
                var bubblePosition = new Vector3(playerRb.transform.position.x + 1, playerRb.transform.position.y + 2, playerRb.transform.position.z);
                transform.position = bubblePosition;
                transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            }
            else
            {
                Destroy(gameObject);
            }

        }

    }

    //Run this when the player is saved from death.
    public void saveLife()
    {

        if (timer > 0)
        {
            shouldFly = true;
        }
        else
        {

            var playerPos = playerRb.transform.position;
                
            Vector3 newPrefabSpawnLocation = new Vector3(playerPos.x, playerPos.y-1, playerPos.z+0.3f);

            Instantiate(plattformPrefab, newPrefabSpawnLocation, new quaternion(0, 0, 0, 0));
        }
    }

}
