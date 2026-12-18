
using UnityEngine;
using UnityEngine.SceneManagement;

public class s_OutOfCamera : MonoBehaviour
{
    [SerializeField] GameObject deathScreen;
    [SerializeField] Camera mainCamera;
    [SerializeField] Transform deathPoint;

    private void Update()
    {
        Vector3 screenPos = mainCamera.WorldToViewportPoint(deathPoint.position);


        if (screenPos.y < 0f && screenPos.z > 0f)
        {
        if(Game.Player.Shield != null)
        {
            Game.Player.Kill();
            return;
        }
            SceneManager.LoadScene(3);
        }
    }
}
