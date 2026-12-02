using UnityEngine;
using UnityEngine.UIElements;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] private PlayerHealthController playerHealth;
    [SerializeField] private UIDocument uiDocument;

    private ProgressBar healthBar;

    private void OnEnable()
    {
        if (playerHealth == null || uiDocument == null) return;

        healthBar = uiDocument.rootVisualElement.Q<ProgressBar>("HealthBar");

        if (healthBar == null) return;

        healthBar.highValue = playerHealth.getMaxHealth;

        playerHealth.HealthChanged += UpdateHealthBar;

        UpdateHealthBar(playerHealth.getCurrentHealth, playerHealth.getCurrentHealth);
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(int previousHealth, int currentHealth)
    {
        if (healthBar == null) return;

        healthBar.value = currentHealth;
        healthBar.title = $"{currentHealth} / {playerHealth.getMaxHealth}";
    }
}