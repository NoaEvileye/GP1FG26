using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class s_scoreHandler : MonoBehaviour
{
    [SerializeField] private GameObject playerObj;
    
    public int score;
    private int additionalScorePlattform;
    private int additionalScoreItem;
    private int maxPlayerY;

    private int comboBonus = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(updateYScore());

    }

    public void comboTracker(bool increaseCombo)
    {
        if (increaseCombo)
        {

            comboBonus += 1;
        }
        else
        {

            comboBonus = 1;
        }

    }

    public void addScorePlattform(int addedScore)
    {
        additionalScorePlattform += addedScore * comboBonus;

        scoreCalculator();
    }



    public void addScoreItem(int addedScore)
    {
        additionalScoreItem += addedScore;
        scoreCalculator();
    }

    IEnumerator updateYScore()
    {

        int currentPlayerY = (int)playerObj.transform.position.y;
        maxPlayerY = currentPlayerY;

        while (true)
        {
            currentPlayerY = (int)playerObj.transform.position.y;

            yield return new WaitForSeconds(1);
            if (currentPlayerY > maxPlayerY)
            {
                maxPlayerY = currentPlayerY;

            }


            Debug.Log(maxPlayerY);

            scoreCalculator();

        }



    }

    public void scoreCalculator()
    {
        score = (maxPlayerY*5) + additionalScorePlattform + additionalScoreItem;
        gameObject.GetComponent<s_LevelGeneration>().increaseDifficulty(score);
    }


}
