using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScalpAttack : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float attackInterval = 1f;

    private float nextAttackTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackInterval;

            TryAttackServerRpc(playerCamera.transform.position, playerCamera.transform.forward);
        }
    }

    [Rpc(SendTo.Server)]
    private void TryAttackServerRpc(Vector3 origin, Vector3 direction)
    {
        if (!IsServer) return;

        Collider[] hits = Physics.OverlapSphere(origin + direction * attackRange, attackRadius);

        HashSet<PlayerHealthController> damagedPlayers = new HashSet<PlayerHealthController>();

        CombatTeamController attackerTeam = GetComponent<CombatTeamController>();

        if (attackerTeam == null) return;
        if (attackerTeam.playerTeam.Value == TeamType.None) return;

        foreach (Collider hit in hits)
        {
            PlayerHealthController targetHealth = hit.GetComponentInParent<PlayerHealthController>();

            if (targetHealth == null) continue;
            if (!damagedPlayers.Add(targetHealth)) continue;

            CombatTeamController targetTeam = targetHealth.GetComponent<CombatTeamController>();

            if (targetTeam == null) continue;
            if (attackerTeam.playerTeam.Value == targetTeam.playerTeam.Value) continue;

            targetHealth.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;

        Gizmos.color = Color.red;

        Vector3 attackPosition = playerCamera.transform.position + playerCamera.transform.forward * attackRange;

        Gizmos.DrawWireSphere(attackPosition, attackRadius);
    }
}
