using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealthController : NetworkBehaviour
{
    public ClientHealthController clientHealthController;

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

    private void Update()
    {
        if (!IsOwner) return;

        if (Keyboard.current.hKey.wasPressedThisFrame)
            RequestDamageServerRpc(10);
    }

    [ServerRpc]
    private void RequestDamageServerRpc(int damage)
    {
        TakeDamage(damage);
    }

    public void TakeDamage(int damage)
    {
        if (!IsServer) return;
        if (currentHealth.Value <= 0) return;

        currentHealth.Value = Mathf.Clamp(currentHealth.Value - damage, 0, maxHealth);

        clientHealthController.UpdateClientHealthSlider(currentHealth.Value);

        if (currentHealth.Value <= 0)
            Die();
    }

    public void OnHealthValueChanged(int previousValue, int newValue)
    {
        Debug.Log($"Health changed: {previousValue} -> {newValue} | IsServer: {IsServer} | IsClient: {IsClient}");

        HealthChanged?.Invoke(previousValue, newValue);
    }

    public event Action<int, int> HealthChanged;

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
