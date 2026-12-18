using UnityEngine;

public class s_CameraFollow : MonoBehaviour
{

    [SerializeField] Transform player;
    float highestY;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       highestY = player.position.y;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(highestY < player.position.y) 
            highestY = player.position.y;


        if (gameObject.transform.position.y < highestY)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x, highestY, gameObject.transform.position.z);
        }
    }
}
