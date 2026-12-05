using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class VacAttack : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float coneAngle = 30f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float damageInterval = 0.2f;

    private float nextAttackTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + damageInterval;

            FireServerRpc(playerCamera.transform.position, playerCamera.transform.forward);
        }
    }

    [Rpc(SendTo.Server)]
    private void FireServerRpc(Vector3 origin, Vector3 direction)
    {
        Collider[] hits = Physics.OverlapSphere(origin, attackRange);

        foreach (Collider hit in hits)
        {
            NetworkObject target = hit.GetComponentInParent<NetworkObject>();

            if (target == null) continue;
            if (target.OwnerClientId == OwnerClientId) continue;

            Vector3 directionToTarget = (hit.bounds.center - origin).normalized;

            float angle = Vector3.Angle(direction, directionToTarget);

            if (angle > coneAngle) continue;

            PlayerHealthController health = target.GetComponent<PlayerHealthController>();

            if (health == null) continue;

            health.TakeDamage(damage);
        }
    }
}
