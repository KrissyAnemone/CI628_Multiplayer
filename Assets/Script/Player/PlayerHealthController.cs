using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerHealthController : NetworkBehaviour
{
    [SerializeField] private int maxHealth = 100;
    public NetworkVariable<int> currentHealth = new NetworkVariable<int>(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // Getters
    public int getMaxHealth => maxHealth;
    public int getCurrentHealth => currentHealth.Value;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // Subscribe health change function to the current health network variable
        currentHealth.OnValueChanged += OnHealthValueChanged;

        // Server sets the value of current health to maxHealth
        if (IsServer)
        {
            // Make currentHealth max value on spawn
            currentHealth.Value = maxHealth;
        }

        // Trigger the event once to ensure initial values are sent out
        OnHealthValueChanged(getCurrentHealth, currentHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe the changes
        currentHealth.OnValueChanged -= OnHealthValueChanged;

        base.OnNetworkDespawn();
    }

    public void TakeDamage(int damage)
    {
        if (!IsServer) return;
        if (currentHealth.Value <= 0) return;

        currentHealth.Value = Mathf.Clamp(currentHealth.Value - damage, 0, maxHealth);

        if (currentHealth.Value <= 0)
            Die();
    }

    public event Action<int, int> HealthChanged;

    public void OnHealthValueChanged(int previousValue, int newValue)
    {
        HealthChanged?.Invoke(previousValue, newValue);
    }

    public void Heal(int amount)
    {
        if (!IsServer) return;
        if (currentHealth.Value <= 0) return;

        currentHealth.Value = Mathf.Min(maxHealth, currentHealth.Value + amount);
    }

    private void Die()
    {
        Debug.Log("Player died!");
    }
}
