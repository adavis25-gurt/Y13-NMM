using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class SceneSwitcher : MonoBehaviour
{
    public static SceneSwitcher Instance { get; private set; }

    [HideInInspector] public UnityEvent<string> sceneLoaded;

    string pendingArgv;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += onSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= onSceneLoaded;
            Instance = null;
        }
    }

    public void SwitchScene(string SceneName, string argv)
    {
        pendingArgv = argv;
        SceneManager.LoadScene(SceneName);
    }

    public void onSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        sceneLoaded?.Invoke(pendingArgv);
    }
}