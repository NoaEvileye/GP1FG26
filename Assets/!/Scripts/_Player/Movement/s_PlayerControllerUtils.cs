
using UnityEngine;

public static class PlayerControllerUtils
{
    public static ControllerGravitySettings.Setting GetGravitySetting(IPlayerController controller, ControllerGravitySettings.SettingSection section)
    {
        return section switch
        {
            ControllerGravitySettings.SettingSection.Ascending => controller.GravitySettings.Ascending,
            ControllerGravitySettings.SettingSection.Descending => controller.GravitySettings.Descending,
            ControllerGravitySettings.SettingSection.Bracing => controller.GravitySettings.Bracing,
            ControllerGravitySettings.SettingSection.Extending => controller.GravitySettings.Extending,
            _ => null,
        };
    }

    public static bool IsPlatformCleared(IPlayerController controller, Collider2D platformCollider)
    {
        const float tolerance = -0.0125f;

        float groundTop = platformCollider.bounds.max.y;
        float playerBottom = controller.RootCollider.bounds.min.y;

        return playerBottom > groundTop - tolerance;
    }
}
