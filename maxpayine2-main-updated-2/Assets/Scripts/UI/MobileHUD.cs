using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Mobile HUD controller: binds UI buttons and joystick to a mobile input singleton.
/// Create a Canvas with Buttons for Fire, Jump, BulletTime and a Joystick object (using existing Joystick.cs).
/// Attach this script to the HUD root and assign references.
/// </summary>
public class MobileHUD : MonoBehaviour
{
    public Joystick movementJoystick; // assign existing joystick UI
    public Button fireButton;
    public Button jumpButton;
    public Button bulletTimeButton;
    public Button pauseButton;

    void Awake()
    {
        if (MobileInput.Instance == null)
        {
            // create a MobileInput in scene if not present
            var go = new GameObject("MobileInput");
            go.AddComponent<MobileInput>();
        }
    }

    void Start()
    {
        if (movementJoystick != null) MobileInput.Instance.SetJoystick(movementJoystick);

        if (fireButton != null)
        {
            fireButton.onClick.AddListener(() => MobileInput.Instance.FirePressed());
        }
        if (jumpButton != null)
        {
            jumpButton.onClick.AddListener(() => MobileInput.Instance.JumpPressed());
        }
        if (bulletTimeButton != null)
        {
            bulletTimeButton.onClick.AddListener(() => MobileInput.Instance.ToggleBulletTime());
        }
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(() => MobileInput.Instance.PausePressed());
        }
    }
}
