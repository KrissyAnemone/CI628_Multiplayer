using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClientHealthController : MonoBehaviour
{
    public Slider healthSlider;
    public TextMeshProUGUI numhealth;

    [SerializeField] private PlayerHealthController playerHealth;

    private void Awake()
    {
        playerHealth = GetComponentInParent<PlayerHealthController>();
    }

    private void OnEnable()
    {
        if (playerHealth == null) return;

        playerHealth.HealthChanged += UpdateClientHealthSlider;

        healthSlider.maxValue = playerHealth.getMaxHealth;

        UpdateClientHealthSlider(playerHealth.getCurrentHealth, playerHealth.getCurrentHealth);
    }

    private void OnDisable()
    {
        if (playerHealth == null) return;

        playerHealth.HealthChanged -= UpdateClientHealthSlider;
    }

    public void UpdateClientHealthSlider(int previousValue, int newHealth)
    {
        healthSlider.value = newHealth;
        numhealth.text = newHealth.ToString();
    }
}