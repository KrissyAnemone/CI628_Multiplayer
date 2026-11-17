using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkGameManager : MonoBehaviour
{
    public string sceneName;

    public static NetworkGameManager Instance { get; private set; }

    private HashSet<ulong> readyPlayers = new HashSet<ulong>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPlayerReady(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        readyPlayers.Add(clientId);

        int playerCount = NetworkManager.Singleton.ConnectedClientsIds.Count;

        if (playerCount >= 2 && readyPlayers.Count == playerCount)
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    public void EndGame()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        readyPlayers.Clear();

        NetworkManager.Singleton.SceneManager.LoadScene("MenuScene", LoadSceneMode.Single);
    }
}
