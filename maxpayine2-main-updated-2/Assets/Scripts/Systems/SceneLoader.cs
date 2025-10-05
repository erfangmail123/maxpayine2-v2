using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Lightweight scene loader helper.
/// Use SceneLoader.LoadScene("SceneName") to load asynchronously.
/// </summary>
public static class SceneLoader
{
    public static void LoadScene(string sceneName)
    {
        // Simple wrapper - use LoadSceneAsync to avoid hitching
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = true;
    }
}
