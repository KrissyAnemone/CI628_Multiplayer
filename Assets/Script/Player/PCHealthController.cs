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

        Canvas playerCanvas = GetComponentInChildren<Canvas>(true);

        if (playerCanvas != null)
            playerCanvas.enabled = IsOwner;

        currentHealth.OnValueChanged += OnHealthValueChanged;

        if (IsServer)
            currentHealth.Value = maxHealth;

        OnHealthValueChanged(currentHealth.Value, currentHealth.Value);
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe the changes
        currentHealth.OnValueChanged -= OnHealthValueChanged;

        base.OnNetworkDespawn();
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

        if (currentHealth.Value <= 0)
            Die();
    }

    public void OnHealthValueChanged(int previousValue, int newValue)
    {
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
        if (!IsServer) return;

        Debug.Log("ded");

        CombatTeamController team = GetComponent<CombatTeamController>();

        if (team == null) return;

        if (team.playerTeam.Value == TeamType.Dentist)
        {
            GameManager.Instance.DentistDied(OwnerClientId);
            TeamManager.Instance.ReplaceDentistWithSpectator(this);
        }
        else if (team.playerTeam.Value == TeamType.Monster)
        {
            GameManager.Instance.MonsterDied();
        }
    }
}
