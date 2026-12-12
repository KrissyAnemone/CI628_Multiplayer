using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class FireballAttack : NetworkBehaviour
{
    [SerializeField] private Camera pcCam;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 0.5f;
    [SerializeField] private float projectileSpeed = 12f;

    private float nextFireTime;

    private void Update()
    {
        if (!IsOwner) return;
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireInterval;

            FireServerRpc(firePoint.position, pcCam.transform.forward);
        }
    }

    [Rpc(SendTo.Server)]
    private void FireServerRpc(Vector3 origin, Vector3 direction)
    {
        if (projectilePrefab == null) return;

        GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));

        FireballProjectile projectileScript = projectile.GetComponent<FireballProjectile>();

        if (projectileScript == null)
        {
            Destroy(projectile);
            return;
        }

        projectileScript.Initialize(direction.normalized * projectileSpeed, OwnerClientId);

        projectile.GetComponent<NetworkObject>().Spawn();
    }
}
