
using Unity.Netcode;
using UnityEngine;

public class SoakProjectile : NetworkBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float gravity = 9.5f;
    [SerializeField] private float floorForgiveness = 0.15f;
    [SerializeField] private float lifetime = 5f;

    private Vector3 velocity;
    private ulong ownerClientId;
    private float spawnTime;
    private bool initialized;

    public void Initialize(Vector3 initialVelocity, ulong owner)
    {
        velocity = initialVelocity;
        ownerClientId = owner;
        initialized = true;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        spawnTime = Time.time;
    }

    private void Update()
    {
        if (!IsServer || !initialized) return;

        if (Time.time >= spawnTime + lifetime)
        {
            Despawn();
            return;
        }

        velocity += Vector3.down * gravity * Time.deltaTime;

        Vector3 movement = velocity * Time.deltaTime;

        if (Physics.Raycast(transform.position, movement.normalized, out RaycastHit hit, movement.magnitude))
        {
            HandleCollision(hit);
            return;
        }

        transform.position += movement;

        if (velocity.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(velocity);
    }

    private void HandleCollision(RaycastHit hit)
    {
        PlayerHealthController targetHealth = hit.collider.GetComponentInParent<PlayerHealthController>();

        if (targetHealth != null)
        {
            CombatTeamController attackerTeam = NetworkManager.Singleton.ConnectedClients[ownerClientId].PlayerObject.GetComponent<CombatTeamController>();

            CombatTeamController targetTeam = targetHealth.GetComponent<CombatTeamController>();

            if (attackerTeam != null && targetTeam != null)
            {
                if (attackerTeam.playerTeam.Value != TeamType.None && attackerTeam.playerTeam.Value != targetTeam.playerTeam.Value)
                {
                    targetHealth.TakeDamage(damage);
                    Despawn();
                }

                return;
            }
        }

        if (hit.normal.y > floorForgiveness)
            Despawn();
    }

    private void Despawn()
    {
        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn(true);
    }
}
