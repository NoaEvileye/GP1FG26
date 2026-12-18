using UnityEngine;
using UnityEngine.SceneManagement;

#nullable enable
public static class Game
{
    public static GameInput Input { get => GameInput.GetInstance(); }
    public static Player? Player { get; private set; }

    private static bool initialized = false;


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {

        Player = Object.FindAnyObjectByType<Player>();
    }
}
