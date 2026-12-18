using UnityEngine;

namespace DevTools
{
    public static class InfiteLifeSaver
    {
        public static void Toggle()
        {
            Game.Player.Shield.infiniteLifeSaver = !Game.Player.Shield.infiniteLifeSaver;
        }

        private static bool callbacksRegistred = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (callbacksRegistred)
            {
                return;
            }

            Game.Input.DevTools.ToggleInfiniteLifesaver.performed += (_) => Toggle();
            callbacksRegistred = true;
        }
    }
    public static class GameSpeed
    {
        private const float ZERO = 0f;
        private const float SUPER_SLOW = 0.5f;
        private const float SLOW = 0.75f;
        private const float DEFAULT = 1f;
        private const float FAST = 1.5f;
        private const float SUPER_FAST = 2f;

        public static GameSpeedSetting Value { get => TimeScaleToSetting(); }

        public static new string ToString()
        {
            return Value.ToString();
        }

        private static readonly float[] gameSpeeds = {  SUPER_SLOW, SLOW, DEFAULT, FAST, SUPER_FAST,};
        private static int gameSpeedIndex = 2;
        private static bool callbacksRegistred = false;


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (callbacksRegistred)
            {
                return;
            }

            var devToolInputs = Game.Input.DevTools;

            devToolInputs.SpeedUp.performed += (_) => IncrementGameSpeed(+1);
            devToolInputs.SpeedDown.performed += (_) => IncrementGameSpeed(-1);

            callbacksRegistred = true;
        }

        private static void IncrementGameSpeed(int indexChange)
        {
            Time.timeScale = gameSpeeds[gameSpeedIndex = Mathf.Clamp(gameSpeedIndex + indexChange, 0, gameSpeeds.Length - 1)];
        }

        private static GameSpeedSetting TimeScaleToSetting()
        {
            if (Time.timeScale == ZERO)
            {
                return GameSpeedSetting.Zero;
            }

            if (Time.timeScale == SUPER_SLOW)
            {
                return GameSpeedSetting.SuperSlow;
            }

            if (Time.timeScale == SLOW)
            {
                return GameSpeedSetting.Slow;
            }

            if (Time.timeScale == DEFAULT)
            {
                return GameSpeedSetting.Default;
            }

            if (Time.timeScale == FAST)
            {
                return GameSpeedSetting.Fast;
            }

            if (Time.timeScale == SUPER_FAST)
            {
                return GameSpeedSetting.SuperFast;
            }

            return GameSpeedSetting.None;
        }

        private static float SettingToTimeScale(GameSpeedSetting speed)
        {
            return speed switch
            {
                GameSpeedSetting.Zero => ZERO,
                GameSpeedSetting.SuperSlow => SUPER_SLOW,
                GameSpeedSetting.Slow => SLOW,
                GameSpeedSetting.Default => DEFAULT,
                GameSpeedSetting.Fast => FAST,
                GameSpeedSetting.SuperFast => SUPER_FAST,
                _ => 1,
            };
        }
    }

    public static class PlayerController
    {
        public static Player.ControllerType Value { get => Player.CurrentControllerType; }
        public static void Set(Player.ControllerType controller)
        {
            Player.CurrentControllerType = controller;
        }

        public static new string ToString()
        {
            return Value.ToString();
        }
    }

}
