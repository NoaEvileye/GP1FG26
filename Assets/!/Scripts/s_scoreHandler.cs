using System;
using System.Collections;
using System.Threading;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class s_scoreHandler : MonoBehaviour
{
    private GameObject playerObj;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int monsterSpawnScore = 5000;
    [SerializeField] private GameObject monsterPrefab;
    [SerializeField] private TextMeshProUGUI scorePopup;
    [SerializeField] private Canvas canvas;
    
    public static int score;
    private int additionalScorePlattform;
    private int additionalScoreItem;
    private int maxPlayerY;

    private int comboBonus = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            score = 0;

            playerObj = GameObject.FindWithTag("Player");
            StartCoroutine(updateYScore());
        }

        scoreText.text = score.ToString();
    }

    public void comboTracker(bool increaseCombo)
    {
        if (increaseCombo)
        {

            comboBonus += 1;
        }
        else
        {

            comboBonus = 0;
        }


    }

    public void addScorePlattform(int addedScore)
    {
        additionalScorePlattform += addedScore * comboBonus;
        scorePopupSpawn(addedScore * comboBonus);
        scoreCalculator();
    }



    public void addScoreItem(int addedScore)
    {

        additionalScoreItem += addedScore;
        scorePopupSpawn(addedScore);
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



            scoreCalculator();

        }



    }

    public void scoreCalculator()
    {
        score = (maxPlayerY*5) + additionalScorePlattform + additionalScoreItem;

        var levelGenerator = gameObject.GetComponent<s_LevelGeneration>();
        if (levelGenerator != null)
        {
            levelGenerator.increaseDifficulty(score);
        }
        
        if (scoreText  != null)
            scoreText.text = score.ToString();

        if(score > monsterSpawnScore && monsterPrefab != null)
        {

            Instantiate(monsterPrefab, new Vector3(0, 0, 0), new quaternion(0, 0, 0, 0));

            monsterSpawnScore = monsterSpawnScore * 2;

        }
    }

    public void scorePopupSpawn(int scoreToPop)
    {


        var thePopUp = Instantiate(scorePopup, new Vector3(0, -8, 0), new quaternion(0, 0, 0, 0));
        Debug.Log(thePopUp);
        thePopUp.text = new string("+") + scoreToPop.ToString();
        thePopUp.transform.SetParent(canvas.transform);
    }


}
