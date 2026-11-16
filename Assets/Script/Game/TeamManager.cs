
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TeamManager : NetworkBehaviour
{
    public static TeamManager Instance;

    private List<PlayerTeamController> players = new List<PlayerTeamController>();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterPlayer(PlayerTeamController player)
    {
        if (!IsServer) return;
        if (players.Contains(player)) return;

        players.Add(player);
        player.playerTeam.Value = TeamType.Dentist;
    }

    public void UnregisterPlayer(PlayerTeamController player)
    {
        if (!IsServer) return;

        players.Remove(player);

        if (player.playerTeam.Value == TeamType.Monster)
            PromoteDentist();
    }

    public void AssignTeams()
    {
        if (!IsServer) return;
        if (players.Count == 0) return;

        foreach (PlayerTeamController player in players)
        {
            if (player != null)
                player.playerTeam.Value = TeamType.Dentist;
        }

        int randomIndex = Random.Range(0, players.Count);

        players[randomIndex].playerTeam.Value = TeamType.Monster;
    }

    private void PromoteDentist()
    {
        List<PlayerTeamController> dentists = new List<PlayerTeamController>();

        foreach (PlayerTeamController player in players)
        {
            if (player != null && player.playerTeam.Value == TeamType.Dentist)
                dentists.Add(player);
        }

        if (dentists.Count == 0) return;

        int randomIndex = Random.Range(0, dentists.Count);

        dentists[randomIndex].playerTeam.Value = TeamType.Monster;
    }
}
