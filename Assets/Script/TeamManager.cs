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

        if (!HasMonster())
        {
            player.playerTeam.Value = TeamType.Monster;
        }
        else
        {
            player.playerTeam.Value = TeamType.Dentist;
        }
    }

    public void UnregisterPlayer(PlayerTeamController player)
    {
        if (!IsServer) return;

        players.Remove(player);

        if (player.playerTeam.Value == TeamType.Monster)
        {
            PromoteDentist();
        }
    }

    private bool HasMonster()
    {
        foreach (PlayerTeamController player in players)
        {
            if (player != null && player.playerTeam.Value == TeamType.Monster)
            {
                return true;
            }
        }

        return false;
    }

    private void PromoteDentist()
    {
        foreach (PlayerTeamController player in players)
        {
            if (player != null && player.playerTeam.Value == TeamType.Dentist)
            {
                player.playerTeam.Value = TeamType.Monster;
                return;
            }
        }
    }
}
