using UnityEngine;
using UnityEngine.UIElements;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] private PlayerHealthController playerHealth;
    [SerializeField] private UIDocument uiDocument;
    private ProgressBar healthBar;

    private void UpdateHealthBar(int previousHealth, int currentHealth)
    {
        if (healthBar == null) return;

        healthBar.value = currentHealth;
        healthBar.title = $"{currentHealth} / {playerHealth.getMaxHealth}";
    }

    private void OnEnable()
    {
        if (playerHealth == null || uiDocument == null) return;

        healthBar = uiDocument.rootVisualElement.Q<ProgressBar>("health-bar");

        if (healthBar == null) return;

        playerHealth.HealthChanged += UpdateHealthBar;
    }
}
