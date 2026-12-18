using System.Drawing;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class s_ScorePopup : MonoBehaviour
{


    private GameObject playerObj;
    private float height = 3;
    private Vector3 playerPos;
    private float scoreOpacity = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObj = GameObject.FindWithTag("Player");
        playerPos = playerObj.transform.position;

       


    }

    // Update is called once per frame
    void Update()
    {

        gameObject.transform.position = new Vector3(playerPos.x - 1.5f, playerPos.y + height, playerPos.z);
        height += 3 * Time.deltaTime;

        gameObject.GetComponent<TextMeshProUGUI>().color = new UnityEngine.Color(0f, 0f, 0f, scoreOpacity);
        
        if (height > 4)
            scoreOpacity -= 2 * Time.deltaTime;

        if (height > 6)
            Destroy(gameObject);

    }
}
