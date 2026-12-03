using UnityEngine;
using UnityEngine.SceneManagement;

public class s_MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(1);

    }

    public void QuitGame()
    {
        Application.Quit();

    }
}
