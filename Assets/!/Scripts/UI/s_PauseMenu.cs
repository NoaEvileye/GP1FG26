using UnityEngine;
using UnityEngine.SceneManagement;

public class s_PauseMenu : BaseActionButtons
{
    [SerializeField] GameObject pauseMenu;

    protected override void OnLeftAction()
    {
        if (gamePaused)
        {
            Resume();
        }
    }

    protected override void OnRightAction()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(1);
    }

    private bool gamePaused = false;

    private void Start()
    {
        pauseMenu.SetActive(false);
    }

    private void Update()
    {
        if (Game.Input.Pause.WasPressedThisFrame())
        {
            if (!gamePaused)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }

        if (gamePaused)
        {
            CheckOptionPressed();
        }
    }

    private void Pause()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        gamePaused = true;
        pauseMenu.SetActive(true);

        Time.timeScale = 0f;
    }


    private void Resume()
    {
        gamePaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1.0f;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
