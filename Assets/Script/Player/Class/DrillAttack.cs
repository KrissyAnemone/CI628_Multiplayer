using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class DrillAttack : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int damage = 2;
    [SerializeField] private float damageInterval = 0.2f;

    private float nextAttackTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + damageInterval;

            TryAttackServerRpc(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );
        }
    }

    [Rpc(SendTo.Server)]
    private void TryAttackServerRpc(Vector3 origin, Vector3 direction)
    {
        if (!IsServer) return;

        if (!Physics.Raycast(origin, direction, out RaycastHit hit, attackRange))
            return;

        PlayerHealthController targetHealth =
            hit.collider.GetComponentInParent<PlayerHealthController>();

        if (targetHealth == null) return;

        CombatTeamController attackerTeam = GetComponent<CombatTeamController>();
        CombatTeamController targetTeam = targetHealth.GetComponent<CombatTeamController>();

        if (attackerTeam == null || targetTeam == null) return;

        if (attackerTeam.playerTeam.Value == TeamType.None) return;

        if (attackerTeam.playerTeam.Value == targetTeam.playerTeam.Value) return;

        targetHealth.TakeDamage(damage);
    }
}
