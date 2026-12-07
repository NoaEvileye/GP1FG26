using UnityEngine;


[System.Serializable]
public class ControllerGravitySettings
{
    [SerializeField] private Setting ascending;
    [SerializeField] private Setting descending;
    [SerializeField] private Setting bracing;
    [SerializeField] private Setting extending;

    public Setting Ascending { get => ascending; }
    public Setting Descending { get => descending; }
    public Setting Bracing { get => bracing; }
    public Setting Extending { get => extending; }

    [System.Serializable]
    public class Setting
    {
        [SerializeField] private float rootGravity;
        [SerializeField] private float upperBodyGravity;
        public float RootGravity { get => rootGravity; }
        public float UpperBodyGravity { get => upperBodyGravity; }
    }

    public enum SettingSection
    {
        Ascending,
        Descending,
        Bracing,
        Extending,
    }
}
