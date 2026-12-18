using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class s_DeathScreenUI : BaseActionButtons
{
    [SerializeField] GameObject deathScreenUI;
    [SerializeField] GameObject scoreText;

    protected override void OnLeftAction()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    protected override void OnRightAction()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    
    private static WaitForSeconds _waitForSeconds_75 = new(.75f);
    private static WaitForSeconds _waitForSeconds_5 = new(.5f);

    private void OnEnable()
    {
        PlayerEvents.DeathSequenceOver.AddListener(OnPlayerDeath);

        deathScreenUI.SetActive(false);
    }

    private void OnDisable()
    {
        PlayerEvents.DeathSequenceOver.RemoveListener(OnPlayerDeath);
    }

    private void Update()
    {
        if (deathScreenUI.activeInHierarchy)
        {
            CheckOptionPressed();
        }
    }

    private void OnPlayerDeath()
    {
        StartCoroutine(ShowUIRoutine());
    }

    private IEnumerator ShowUIRoutine()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        yield return _waitForSeconds_5;
        deathScreenUI.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        yield return _waitForSeconds_75;
        scoreText.SetActive(true);
    }
}
