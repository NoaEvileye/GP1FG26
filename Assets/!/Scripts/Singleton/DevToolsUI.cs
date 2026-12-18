using Luscious;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DevToolsUI : Singleton<DevToolsUI>
{
    private void Start()
    {
        gameObject.SetActive(false);

        Game.Input.DevTools.ToggleShowKeybinds.performed += OnToggleShowKeybindsPerformed;
        Game.Input.DevTools.ResetLevel.performed += OnResetLevelPerformed;
        Game.Input.DevTools.QuitToMain.performed += OnQuitToMainPerformed;
    }

    private void OnToggleShowKeybindsPerformed(InputAction.CallbackContext _)
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void OnResetLevelPerformed(InputAction.CallbackContext _)
    {
        SceneManager.LoadScene(2);
    }

    private void OnQuitToMainPerformed(InputAction.CallbackContext _)
    {
        SceneManager.LoadScene(1);
    }
}