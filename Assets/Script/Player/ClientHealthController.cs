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
        if (playerHealth == null) return;

        numhealth.text = playerHealth.getMaxHealth.ToString(); 
        healthSlider.value = playerHealth.getMaxHealth;
    }

    public void UpdateClientHealthSlider(int newHealth)
    {
        if (newHealth <= 0)
        {
            numhealth.text = "0";
            healthSlider.value = newHealth;
        }

        healthSlider.value = newHealth;
        numhealth.text = newHealth.ToString();
    }
}
