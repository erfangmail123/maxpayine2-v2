using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Very small health bar script that expects:
/// - a Slider component assigned as healthSlider
/// - a Player Health script that exposes currentHealth and maxHealth (public fields or properties)
/// Attach to a UI canvas object.
/// </summary>
public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public GameObject player; // assign player GameObject

    private IHealth health;

    void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("HealthBar: player not assigned.");
            enabled = false;
            return;
        }

        health = player.GetComponent<IHealth>();
        if (health == null)
        {
            Debug.LogWarning("HealthBar: player does not implement IHealth interface.");
            enabled = false;
            return;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = health.MaxHealth;
            healthSlider.value = health.CurrentHealth;
        }
    }

    void Update()
    {
        if (healthSlider != null && health != null)
        {
            healthSlider.value = health.CurrentHealth;
        }
    }
}

// Simple interface to connect existing Health.cs implementation
public interface IHealth
{
    float CurrentHealth { get; }
    float MaxHealth { get; }
}