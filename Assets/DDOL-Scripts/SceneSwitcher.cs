using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class SceneSwitcher : MonoBehaviour
{
    public static SceneSwitcher Instance { get; private set; }

    public UnityEvent<string> sceneLoaded;

    public void SwitchScene(string SceneName, string argv)
    {
        Scene scene = SceneManager.GetSceneByName(SceneName);
        if (!scene.IsValid()) { return; }

        SceneManager.LoadScene(scene.name);
        sceneLoaded.Invoke(argv);
    }
}