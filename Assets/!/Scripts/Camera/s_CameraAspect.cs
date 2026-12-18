using Unity.Cinemachine;
using UnityEngine;

public class s_CameraAspect : MonoBehaviour
{
    // .5f camerawidth => 12.25f distance
    // 1f camerawidth => 6.125f distance

    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private CinemachinePositionComposer positionComposer;

    [Header("Settings")]
    [Range(0, 1)]
    [SerializeField] private float cameraWidth = .5f;
    [SerializeField] private float widthDistanceRatio = 6.125f; // 6.125f is default.
    private float playAreaPaddingX = 0f;

    private void Awake()
    {
        SetCamera();
    }

    private void OnValidate()
    {
        SetCamera();
    }

    private void SetCamera()
    {
        if (positionComposer == null)
        {
            return;
        }
        float paddingRelative = (playAreaPaddingX / 2f) / 10;
        mainCamera.rect = new Rect(0.5f - cameraWidth / 2f, 0f, cameraWidth, 1);
        positionComposer.CameraDistance = widthDistanceRatio / (cameraWidth - paddingRelative);
    }

}
