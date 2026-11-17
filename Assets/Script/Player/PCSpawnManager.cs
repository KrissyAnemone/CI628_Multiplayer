using Unity.Netcode;
using UnityEngine;

public class PlayerSpawnManager : NetworkBehaviour
{
    [SerializeField] private Transform spawnPoints; // get the spawnpoints parent object
    private Transform[] availableSpawnPoints; // an array to hold the spawn points
    
    private void Awake()
    {
        availableSpawnPoints = new Transform[spawnPoints.childCount]; // set the array to the correct size

        for (int i = 0; i < availableSpawnPoints.Length; i++)
        {
            availableSpawnPoints[i] = spawnPoints.GetChild(i); // for each spawnpoint in the parent object, add to the array
        }
    }
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        int spawnIndex = 0;

        foreach (ulong clientId in NetworkManager.ConnectedClientsIds) // for each connected client, get the player object
        { 
            NetworkObject player = NetworkManager.ConnectedClients[clientId].PlayerObject;

            if (player != null && spawnIndex < availableSpawnPoints.Length) // if the player exists and a spawn point is available
            {
                Transform spawnPoint = availableSpawnPoints[spawnIndex];

                // assign the player's position and rotation to this transform
                player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
                
                // move to the next spawn point in the list
                spawnIndex++;
            }
        }
    }
}