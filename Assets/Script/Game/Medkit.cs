using Unity.Netcode;
using UnityEngine;

public class Medkit : NetworkBehaviour
{
    [SerializeField] private int healAmount = 75;

    private MedkitSpawner medkitSpawner;
    private bool collected;

    public void SetSpawner(MedkitSpawner spawner)
    {
        medkitSpawner = spawner;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger detected: " + other.gameObject.name);

        if (!IsServer || collected) return;

        if (!other.TryGetComponent(out CombatTeamController team))
            return;

        if (team.playerTeam.Value != TeamType.Dentist)
            return;

        if (!other.TryGetComponent(out PlayerHealthController health))
            return;

        collected = true;

        health.Heal(healAmount);

        medkitSpawner.SetSpawned(false);

        NetworkObject.Despawn(true);
    }
}