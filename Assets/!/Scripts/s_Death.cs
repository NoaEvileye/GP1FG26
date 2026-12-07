using UnityEngine;
using UnityEngine.SceneManagement;

public class s_Death : MonoBehaviour
{

    private void OnBecameInvisible()
    {
        Debug.Log("Player Died");
        SceneManager.LoadScene("PogoTest");
    }
}
