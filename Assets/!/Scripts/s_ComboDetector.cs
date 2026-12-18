using Unity.VisualScripting;
using UnityEngine;

public class s_ComboDetector : MonoBehaviour
{
    [SerializeField] private int scoreGain;

    private GameObject playerObj;

    private bool jumpedOn = false;

    private void Start()
    {
        playerObj = GameObject.FindWithTag("Player");
    }


    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {


        if (collision.gameObject == playerObj)
        {

            var playerController = Game.Player.Controller;

            bool didLand = PlayerControllerUtils.IsPlatformCleared(playerController, gameObject.GetComponent<Collider2D>());

            var statHandler = GameObject.FindWithTag("LevelGenerator");

            if (!jumpedOn && didLand)
            {

                statHandler.GetComponent<s_scoreHandler>().comboTracker(true);
                statHandler.GetComponent<s_scoreHandler>().addScorePlattform(scoreGain);
                jumpedOn = true;


            }
            else if (didLand)
            {

                statHandler.GetComponent<s_scoreHandler>().comboTracker(false);

            }
        }






    }

}
