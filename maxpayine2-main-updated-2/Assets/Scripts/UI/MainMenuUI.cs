using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Button newGameButton;
    public Button continueButton;
    public Button quitButton;
    void Start()
    {
        if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGame);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
    }

    void OnNewGame()
    {
        // create or find LevelManager
        if (LevelManager.Instance == null)
        {
            var go = new GameObject("LevelManager");
            go.AddComponent<LevelManager>();
        }
        LevelManager.Instance.StartNewGame();
    }

    void OnContinue()
    {
        if (LevelManager.Instance == null)
        {
            var go = new GameObject("LevelManager");
            go.AddComponent<LevelManager>();
        }
        LevelManager.Instance.ContinueGame();
    }

    void OnQuit()
    {
        Application.Quit();
    }
}
