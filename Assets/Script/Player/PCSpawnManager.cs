using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
public class PlayerSpawnManager : MonoBehaviour
{
    // Assign spawn points in the inspector
    [SerializeField] private Transform spawnPoints;

    // List to hold available spawn points
    private List<Transform> availableSpawnPoints = new();
    
    private void Awake()
    {
        // Add the spawn points to the list
        foreach (Transform spawnPoint in spawnPoints)
        {
            availableSpawnPoints.Add(spawnPoint);
        }
    }
    
    private void Start()
    {
        // Accessing the network manager and adding our function as a callback
        NetworkManager.Singleton.ConnectionApprovalCallback = ApproveConnection;
    }

    // Callback function
    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        // Choose a spawn point
        Transform spawnPoint = SelectSpawnPoint();

        // Approve the client's connection
        response.Approved = true;
        
        // Assign a playerobject
        response.CreatePlayerObject = true;
        
        // Null means use the Default Player Prefab.
        response.PlayerPrefabHash = null;
        
        // Set the spawn position
        response.Position = spawnPoint.position;
        response.Rotation = spawnPoint.rotation;
        
        // Finish approval process
        response.Pending = false;
    }

    private Transform SelectSpawnPoint()
    {
        // Select a random point from the list
        int index = Random.Range(0, availableSpawnPoints.Count);
        Transform selectedSpawnPoint = availableSpawnPoints[index];
        
        // Prevent duplicates
        availableSpawnPoints.RemoveAt(index);
        
        // Return the transforms
        return selectedSpawnPoint;
    }
}