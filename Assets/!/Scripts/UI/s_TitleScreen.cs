using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenUI : BaseActionButtons
{
    private void Update()
    {
        CheckOptionPressed();
    }

    protected override void OnLeftAction()
    {
        SceneManager.LoadScene(1);
    }

    protected override void OnRightAction()
    {
        Application.Quit();
    }
}
