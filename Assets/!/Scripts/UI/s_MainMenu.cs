using UnityEngine.SceneManagement;

public class MainMenuUI : BaseActionButtons
{
    private void Update()
    {
        CheckOptionPressed();
    }

    protected override void OnLeftAction()
    {
        SceneManager.LoadScene(2);
    }

    protected override void OnRightAction()
    {
        SceneManager.LoadScene(0);
    }
}
