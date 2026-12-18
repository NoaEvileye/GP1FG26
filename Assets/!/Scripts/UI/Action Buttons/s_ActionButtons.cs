using UnityEngine;
using UnityEngine.UI;

public class s_ActionButtons : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    public Button Left { get => leftButton; }
    public Button Right { get => rightButton; }
}
