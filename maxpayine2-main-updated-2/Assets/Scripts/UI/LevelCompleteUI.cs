using UnityEngine;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    public Button nextButton;
    public Button menuButton;

    void Start()
    {
        if (nextButton != null) nextButton.onClick.AddListener(OnNext);
        if (menuButton != null) menuButton.onClick.AddListener(OnMenu);
    }

    void OnNext()
    {
        LevelManager.Instance.CompleteLevel(); // loads next level
    }

    void OnMenu()
    {
        SceneLoader.LoadScene("MainMenu");
    }
}
