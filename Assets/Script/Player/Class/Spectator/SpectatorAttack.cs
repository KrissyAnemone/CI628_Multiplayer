
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpectatorAttack : NetworkBehaviour
{
    [SerializeField] private Camera spectatorCam;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackInterval = 1f;

    private float nextAttackTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackInterval;

            AttackServerRpc(spectatorCam.transform.position, spectatorCam.transform.forward);
        }
    }

    [Rpc(SendTo.Server)]
    private void AttackServerRpc(Vector3 origin, Vector3 direction)
    {
        if (!IsServer) return;

        Collider[] hits = Physics.OverlapSphere(origin + direction * attackRange, attackRadius);

        HashSet<PlayerHealthController> damagedPlayers = new HashSet<PlayerHealthController>();

        foreach (Collider hit in hits)
        {
            PlayerHealthController targetHealth = hit.GetComponentInParent<PlayerHealthController>();

            if (targetHealth == null) continue;
            if (!damagedPlayers.Add(targetHealth)) continue;

            CombatTeamController targetTeam = targetHealth.GetComponent<CombatTeamController>();

            if (targetTeam == null) continue;
            if (targetTeam.playerTeam.Value != TeamType.Monster) continue;

            targetHealth.TakeDamage(damage);
        }
    }
}
