using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TeamManager : NetworkBehaviour
{
    public static TeamManager Instance;

    [SerializeField] private NetworkObject monsterPrefab;

    private Dictionary<ulong, PlayerTeamController> players = new Dictionary<ulong, PlayerTeamController>();

    private bool teamsAssigned;
    private bool monsterSpawned;
    private ulong monsterClientId;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterPlayer(PlayerTeamController player)
    {
        if (!IsServer || player == null) return;

        ulong clientId = player.OwnerClientId;

        if (players.ContainsKey(clientId)) return;

        players.Add(clientId, player);

        if (teamsAssigned)
            player.playerTeam.Value = TeamType.Dentist;

        Debug.Log("Registered player: " + clientId);
    }

    public void UnregisterPlayer(PlayerTeamController player)
    {
        if (!IsServer || player == null) return;

        ulong clientId = player.OwnerClientId;

        players.Remove(clientId);

        if (teamsAssigned && !monsterSpawned && clientId == monsterClientId)
            AssignReplacementMonster();
    }

    public void PlayerReady(PlayerTeamController player)
    {
        if (!IsServer || player == null) return;

        if (!players.ContainsKey(player.OwnerClientId))
            RegisterPlayer(player);

        if (player.isReady.Value) return;

        player.isReady.Value = true;

        if (!teamsAssigned)
            AssignTeams();

        if (player.playerTeam.Value == TeamType.None)
            player.playerTeam.Value = TeamType.Dentist;

        Debug.Log("Player " + player.OwnerClientId + " ready. Team: " + player.playerTeam.Value);

        if (player.playerTeam.Value == TeamType.Monster)
            SpawnMonster(player);
    }

    private void AssignTeams()
    {
        if (!IsServer || players.Count == 0) return;

        List<PlayerTeamController> availablePlayers = new List<PlayerTeamController>(players.Values);

        int randomIndex = Random.Range(0, availablePlayers.Count);

        PlayerTeamController selectedPlayer = availablePlayers[randomIndex];

        monsterClientId = selectedPlayer.OwnerClientId;

        foreach (PlayerTeamController player in availablePlayers)
        {
            player.playerTeam.Value = player == selectedPlayer? TeamType.Monster : TeamType.Dentist;
        }

        teamsAssigned = true;

        Debug.Log("Monster selected: " + monsterClientId);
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

        if (selectedPlayer.isReady.Value)
            SpawnMonster(selectedPlayer);
    }

    private void SpawnMonster(PlayerTeamController player)
    {
        if (!IsServer || monsterSpawned) return;
        if (monsterPrefab == null) return;

        monsterSpawned = true;

        Vector3 spawnPosition = player.transform.position;
        Quaternion spawnRotation = player.transform.rotation;
        ulong clientId = player.OwnerClientId;

        NetworkObject monster = Instantiate(monsterPrefab, spawnPosition, spawnRotation);

        player.NetworkObject.Despawn(true);

        monster.SpawnAsPlayerObject(clientId);

        Debug.Log("Monster spawned for client: " + clientId);
    }
}
