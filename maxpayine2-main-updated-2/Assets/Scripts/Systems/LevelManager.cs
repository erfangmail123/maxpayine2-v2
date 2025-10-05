using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Simple Level Manager for stage-based gameplay.
/// - Put Level scenes names in the inspector in order.
/// - Call StartNewGame() or ContinueGame() from MainMenu.
/// - Saves current level index using PlayerPrefs ("current_level_index").
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Tooltip("Ordered list of scene names for each level.")]
    public List<string> levels = new List<string>();

    public int currentLevelIndex = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // If no levels assigned, try to fallback to build settings (not ideal)
        if (levels.Count == 0)
        {
            Debug.LogWarning("LevelManager: no levels assigned in inspector.");
        }
    }

    public void StartNewGame()
    {
        currentLevelIndex = 0;
        SaveProgress();
        LoadCurrentLevel();
    }

    public void ContinueGame()
    {
        currentLevelIndex = PlayerPrefs.GetInt("current_level_index", 0);
        LoadCurrentLevel();
    }

    public void LoadCurrentLevel()
    {
        if (levels.Count == 0) return;
        string sceneName = levels[Mathf.Clamp(currentLevelIndex, 0, levels.Count - 1)];
        SceneLoader.LoadScene(sceneName);
    }

    public void CompleteLevel()
    {
        currentLevelIndex++;
        SaveProgress();
        if (currentLevelIndex >= levels.Count)
        {
            // All levels complete: show level complete or loop to menu
            Debug.Log("All levels complete!");
            SceneLoader.LoadScene("LevelComplete");
        }
        else
        {
            LoadCurrentLevel();
        }
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("current_level_index", currentLevelIndex);
        PlayerPrefs.Save();
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("current_level_index");
    }
}
