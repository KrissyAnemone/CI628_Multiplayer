using Unity.Netcode;

public class CombatTeamController : NetworkBehaviour
{
    public NetworkVariable<TeamType> playerTeam = new NetworkVariable<TeamType>(TeamType.None, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
}

