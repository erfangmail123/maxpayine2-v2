using UnityEngine;

/// <summary>
/// Simple Bullet Time manager: toggles Time.timeScale between normal and slowed.
/// Make sure physics and animations behave under scaled time; adjust fixedDeltaTime.
/// </summary>
public class BulletTimeManager : MonoBehaviour
{
    public static BulletTimeManager Instance;
    public float slowTimeScale = 0.2f;
    private bool isSlowed = false;
    private float normalFixedDelta;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
        normalFixedDelta = Time.fixedDeltaTime;
    }

    void Update()
    {
        // consume requests from MobileInput (e.g., button pressed)
        if (MobileInput.Instance != null && MobileInput.Instance.ConsumeBulletTimeRequest())
        {
            ToggleSlow();
        }
    }

    public void ToggleSlow()
    {
        isSlowed = !isSlowed;
        if (isSlowed)
        {
            Time.timeScale = slowTimeScale;
            Time.fixedDeltaTime = normalFixedDelta * slowTimeScale;
        }
        else
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = normalFixedDelta;
        }
    }

    public bool IsSlowed() { return isSlowed; }
}
