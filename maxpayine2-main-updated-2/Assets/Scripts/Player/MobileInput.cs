using UnityEngine;
/// <summary>
/// MobileInput is a simple singleton that exposes movement and button events for mobile HUD.
/// This is intentionally lightweight so PlayerController and PlayerShooting can read values each frame.
/// </summary>
public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }

    private Joystick joystick;
    public Vector2 Movement { get; private set; }
    public bool FireHeld { get; private set; }
    public bool JumpPressedFlag { get; private set; }
    public bool BulletTimeToggleRequested { get; private set; }
    public bool PauseRequested { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // read joystick if available
        if (joystick != null)
        {
            Movement = new Vector2(joystick.Horizontal, joystick.Vertical);
        }
        else
        {
            Movement = Vector2.zero;
        }

        // Reset one-shot flags (Jump) after governed by consumer
        // Consumers should call ConsumeJump() after using it.
    }

    public void SetJoystick(Joystick j) { joystick = j; }

    public void FirePressed() { FireHeld = true; }
    public void FireReleased() { FireHeld = false; }

    public void JumpPressed() { JumpPressedFlag = true; }
    public bool ConsumeJump()
    {
        if (JumpPressedFlag) { JumpPressedFlag = false; return true; }
        return false;
    }

    public void ToggleBulletTime() { BulletTimeToggleRequested = true; }
    public bool ConsumeBulletTimeRequest()
    {
        if (BulletTimeToggleRequested) { BulletTimeToggleRequested = false; return true; }
        return false;
    }

    public void PausePressed() { PauseRequested = true; }
    public bool ConsumePauseRequest()
    {
        if (PauseRequested) { PauseRequested = false; return true; }
        return false;
    }
}
