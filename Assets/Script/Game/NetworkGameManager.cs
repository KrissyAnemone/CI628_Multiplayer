using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkGameManager : MonoBehaviour
{
    // Scene name
    public string sceneName;

    // Game Manager Instance
    public static NetworkGameManager Instance { get; private set; }

    // List of Ready Players
    private HashSet<ulong> readyPlayers = new HashSet<ulong>();

    private void Awake()
    {
        Instance = this;
    }

    public void SetPlayerReady(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        // Add the calling player to the HashSet
        readyPlayers.Add(clientId);
        
        int playerCount = NetworkManager.Singleton.ConnectedClientsIds.Count;
        
        if (playerCount >= 2 && readyPlayers.Count == playerCount)
        {
            // If there are at least two players and all are ready, load the scene
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }

    public void EndGame()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        // Clear the list
        readyPlayers.Clear();
        
        // Return to the menu scene when the game ends
        NetworkManager.Singleton.SceneManager.LoadScene("MenuScene", LoadSceneMode.Single);
    }
}