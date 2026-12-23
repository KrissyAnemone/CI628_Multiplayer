using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeamManager : NetworkBehaviour
{
    public static TeamManager Instance;

    [SerializeField] private NetworkObject monsterPrefab;
    [SerializeField] private NetworkObject spectatorPrefab;

    [SerializeField] private Transform monsterSpawnPoint;
    [SerializeField] private Transform[] dentistSpawnPoints;

    private Dictionary<ulong, PlayerTeamController> players = new Dictionary<ulong, PlayerTeamController>();

    private bool teamsAssigned;
    private bool monsterSpawned;
    private ulong monsterClientId;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer) return;

        NetworkManager.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager != null && NetworkManager.SceneManager != null)
            NetworkManager.SceneManager.OnLoadEventCompleted -= OnSceneLoadCompleted;

        if (Instance == this)
            Instance = null;

        base.OnNetworkDespawn();
    }

    private void OnSceneLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!IsServer || teamsAssigned) return;

        foreach (ulong clientId in NetworkManager.ConnectedClientsIds)
        {
            NetworkObject playerObject = NetworkManager.ConnectedClients[clientId].PlayerObject;

            if (playerObject == null) continue;

            PlayerTeamController player = playerObject.GetComponent<PlayerTeamController>();

            if (player != null)
                RegisterPlayer(player);
        }

        AssignTeams();
    }

    public void RegisterPlayer(PlayerTeamController player)
    {
        if (!IsServer || player == null) return;

        ulong clientId = player.OwnerClientId;

        if (players.ContainsKey(clientId)) return;

        players.Add(clientId, player);

        if (teamsAssigned)
            player.playerTeam.Value = TeamType.Dentist;

        //Debug.Log("Registered player: " + clientId);
    }

    public void UnregisterPlayer(PlayerTeamController player)
    {
        if (!IsServer || player == null) return;

        ulong clientId = player.OwnerClientId;

        players.Remove(clientId);

        if (teamsAssigned && !monsterSpawned && clientId == monsterClientId)
            AssignReplacementMonster();
    }

    private void AssignTeams()
    {
        if (!IsServer || players.Count == 0 || teamsAssigned) return;

        List<PlayerTeamController> availablePlayers = new List<PlayerTeamController>(players.Values);

        int randomIndex = Random.Range(0, availablePlayers.Count);

        PlayerTeamController selectedPlayer = availablePlayers[randomIndex];

        monsterClientId = selectedPlayer.OwnerClientId;

        foreach (PlayerTeamController player in availablePlayers)
        {
            if (player == selectedPlayer)
                player.playerTeam.Value = TeamType.Monster;
            else
            {
                player.playerTeam.Value = TeamType.Dentist;
                GameManager.Instance.RegisterDentist(player.OwnerClientId);
            }
        }

        teamsAssigned = true;

        //Debug.Log("Monster selected: " + monsterClientId);

        SpawnMonster(selectedPlayer);
    }

    private void AssignReplacementMonster()
    {
        if (players.Count == 0)
        {
            teamsAssigned = false;
            return;
        }

        List<PlayerTeamController> availablePlayers = new List<PlayerTeamController>(players.Values);

        int randomIndex = Random.Range(0, availablePlayers.Count);

        PlayerTeamController selectedPlayer = availablePlayers[randomIndex];

        monsterClientId = selectedPlayer.OwnerClientId;

        foreach (PlayerTeamController player in availablePlayers)
        {
            player.playerTeam.Value = player == selectedPlayer? TeamType.Monster : TeamType.Dentist;
        }

        SpawnMonster(selectedPlayer);
    }

    private void SpawnMonster(PlayerTeamController player)
    {
        if (!IsServer || monsterSpawned || monsterPrefab == null) return;
        if (monsterSpawnPoint == null) return;

        ulong clientId = player.OwnerClientId;

        NetworkObject monster = Instantiate(monsterPrefab, monsterSpawnPoint.position, monsterSpawnPoint.rotation);

        CombatTeamController combatTeam = monster.GetComponent<CombatTeamController>();

        if (combatTeam == null)
        {
            Destroy(monster.gameObject);
            return;
        }

        combatTeam.playerTeam.Value = TeamType.Monster;

        monsterSpawned = true;

        player.NetworkObject.Despawn(true);

        monster.SpawnAsPlayerObject(clientId);

        //Debug.Log("Monster spawned for client: " + clientId);
    }

    public Transform GetDentistSpawnPoint(ulong clientId)
    {
        if (!IsServer) return null;

        List<ulong> dentistClients = new List<ulong>(NetworkManager.ConnectedClientsIds);

        dentistClients.Remove(monsterClientId);
        dentistClients.Sort();

        int index = dentistClients.IndexOf(clientId);

        if (index < 0 || index >= dentistSpawnPoints.Length)
            return null;

        return dentistSpawnPoints[index];
    }

    public void ReplaceDentistWithSpectator(PlayerHealthController player)
    {
        if (!IsServer || player == null) return;
        if (spectatorPrefab == null) return;

        ulong clientId = player.OwnerClientId;

        Vector3 spawnPosition = player.transform.position;
        Quaternion spawnRotation = player.transform.rotation;

        NetworkObject oldPlayer = player.NetworkObject;

        oldPlayer.Despawn(true);

        NetworkObject spectator = Instantiate(spectatorPrefab, spawnPosition, spawnRotation);

        spectator.SpawnAsPlayerObject(clientId);

        //Debug.Log("Spectator spawned for client: " + clientId);
    }

}
