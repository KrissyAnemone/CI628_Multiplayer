using Unity.Netcode;
using UnityEngine;

public class PCReady : NetworkBehaviour
{
    public void Ready()
    {
        if (IsOwner) ReadyRpc();
    }

    [Rpc(SendTo.Server)]
    private void ReadyRpc()
    {
        NetworkGameManager.Instance.SetPlayerReady(OwnerClientId);
    }
}
