using UnityEngine;
using Unity.Netcode;

public class EXAMPLE_WinZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (player != null && player.IsPlayerObject)
            NetworkGameManager.Instance.EndGame();
    }
}
