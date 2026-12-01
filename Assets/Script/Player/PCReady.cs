using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PCReady : NetworkBehaviour
{
    public NetworkVariable<FixedString32Bytes> Username = new();

    public override void OnNetworkSpawn()
    {
        // Assign default username if empty
        if (IsServer && Username.Value.IsEmpty)
            Username.Value = $"Player {OwnerClientId}";
    }

    public void Ready()
    {
        if (IsOwner) ReadyRpc();
    }

    [Rpc(SendTo.Server)]
    private void ReadyRpc()
    {
        NetworkGameManager.Instance.SetPlayerReady(OwnerClientId);
    }

    public void SetUsername(string username)
    {
        if (!IsOwner) return;

        // Remove empty space
        username = username.Trim();

        // Limit usernames
        if (username.Length == 0) return;
        if (username.Length > 16) username = username[..16];

        SetUsernameRpc(username);
    }

    [Rpc(SendTo.Server)]
    private void SetUsernameRpc(string username)
    {
        Username.Value = username;
    }
}
