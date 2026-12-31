using Unity.Netcode;
using UnityEngine;

public class MedkitSpawner : NetworkBehaviour
{
    public bool isSpawned;

    [SerializeField] private GameObject medkitPrefab;
    [SerializeField] private Transform spawnPoint;

    private float spawnTimer;
    private const float SpawnInterval = 25f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        SpawnMedkit();
    }

    private void Update()
    {
        if (!IsServer || isSpawned) return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= SpawnInterval)
        {
            spawnTimer = 0f;
            SpawnMedkit();
        }
    }

    private void SpawnMedkit()
    {
        GameObject medkit = Instantiate(medkitPrefab, spawnPoint.position, spawnPoint.rotation);

        NetworkObject networkObject = medkit.GetComponent<NetworkObject>();

        Medkit medkitScript = medkit.GetComponent<Medkit>();
        medkitScript.SetSpawner(this);

        networkObject.Spawn();

        isSpawned = true;
    }

    public void SetSpawned(bool value)
    {
        if (!IsServer) return;

        isSpawned = value;
    }
}