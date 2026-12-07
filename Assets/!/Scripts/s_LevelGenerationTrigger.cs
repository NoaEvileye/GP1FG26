using UnityEngine;

public class s_LevelGenerationTrigger : MonoBehaviour
{
    private GameObject levelGenerator;

    [SerializeField] private int stageYCenterDifference = 25;
    private int stageYCenter;

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {

        Debug.Log("Triggered");

        levelGenerator = GameObject.FindWithTag("LevelGenerator");

        int intYPosition = (int)transform.position.y;

        stageYCenter =  intYPosition - stageYCenterDifference;

        levelGenerator.GetComponent<s_LevelGeneration>().generateLevel(stageYCenter);
        levelGenerator.GetComponent<s_LevelGeneration>().despawnLevel();

        Destroy(gameObject);
    }


}
