using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoakAttack : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 0.25f;
    [SerializeField] private float projectileSpeed = 12f;

    private float nextFireTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireInterval;

            FireServerRpc(firePoint.position, playerCamera.transform.forward);
        }
    }

    [Rpc(SendTo.Server)]
    private void FireServerRpc(Vector3 origin, Vector3 direction)
    {
        if (projectilePrefab == null) return;

        GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));

        SoakProjectile water = projectile.GetComponent<SoakProjectile>();

        if (water == null)
        {
            Destroy(projectile);
            return;
        }

        water.Initialize(direction.normalized * projectileSpeed, OwnerClientId);

        projectile.GetComponent<NetworkObject>().Spawn();
    }
}
