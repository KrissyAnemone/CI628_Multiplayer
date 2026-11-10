using Unity.Netcode;
using UnityEngine;

public enum TeamType
{
    None,
    Monster,
    Dentist
}

public class PlayerTeamController : NetworkBehaviour
{
    public NetworkVariable<TeamType> playerTeam = new NetworkVariable<TeamType>(TeamType.None, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsClient)
            TeamManager.Instance.RegisterPlayer(this);

        base.OnNetworkSpawn();
    }

    public override void OnNetworkDespawn()
    {
        if (IsClient && TeamManager.Instance != null)
            TeamManager.Instance.UnregisterPlayer(this);

        base.OnNetworkDespawn();
    }
}
