using UnityEngine;
using Luscious;
using UnityEngine.InputSystem;

public class GameInput :  Singleton<GameInput>
{
    [Header("Inputs")]
    [SerializeField] private InputActionReference pause;
    [SerializeField] private InputActionReference leftOption;
    [SerializeField] private InputActionReference rightOption;
    

    [Space]
    [SerializeField] private DevToolInputs devToolInputs;

    public InputAction LeftOption { get => leftOption; }
    public InputAction RightOption { get => rightOption; }
    public InputAction Pause { get => pause; }

    public DevToolInputs DevTools { get => devToolInputs; }


    protected override void OnSingletonAwake()
    {
        if (devToolInputs.Enabled)
        {
            EnableDevTools();
        }

        pause.action.Enable();
        leftOption.action.Enable();
        rightOption.action.Enable();
    }

    private void EnableDevTools()
    {
        devToolInputs.SpeedDown.Enable();
        devToolInputs.SpeedUp.Enable();
        devToolInputs.ChoosePhysicsController.Enable();
        devToolInputs.ChooseDoodleController.Enable();
        devToolInputs.ResetLevel.Enable();
        devToolInputs.QuitToMain.Enable();
    }

    [System.Serializable]
    public class DevToolInputs
    {
        [SerializeField] private bool enabled;

        [Space]
        [SerializeField] private InputActionReference toggleShowKeybinds;

        [Space]
        [SerializeField] private InputActionReference speedDown;
        [SerializeField] private InputActionReference speedUp;

        [Space]
        [SerializeField] private InputActionReference choosePhysicsController;
        [SerializeField] private InputActionReference chooseDoodleController;

        [Space]
        [SerializeField] private InputActionReference resetLevel;
        [SerializeField] private InputActionReference quitToMain;

        [Space]
        [SerializeField] private InputActionReference toggleInfiniteLifesaver;

        public bool Enabled { get => enabled; }
        public InputAction ToggleShowKeybinds { get => toggleShowKeybinds.action; }
        public InputAction SpeedDown { get => speedDown.action; }
        public InputAction SpeedUp { get => speedUp.action; }
        public InputAction ChoosePhysicsController { get => choosePhysicsController.action; }
        public InputAction ChooseDoodleController { get => chooseDoodleController.action; }
        public InputAction ResetLevel { get => resetLevel.action; }
        public InputAction QuitToMain { get => quitToMain.action; }
        public InputAction ToggleInfiniteLifesaver { get => toggleInfiniteLifesaver.action; }
    }
}
