using UnityEngine;

namespace DevTools
{
    public static class GameSpeed
    {
        public const float ZERO = 0.5f;
        public const float SUPER_SLOW = 0.5f;
        public const float SLOW = 0.75f;
        public const float DEFAULT = 1f;
        public const float FAST = 1.5f;
        public const float SUPER_FAST = 2f;

        public static GameSpeedSetting Value { get => TimeScaleToSetting(); }
        public static new string ToString()
        {
            return Value.ToString();
        }
        public static void Set(GameSpeedSetting speed = GameSpeedSetting.Default)
        {
            Time.timeScale = SettingToTimeScale(speed);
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
