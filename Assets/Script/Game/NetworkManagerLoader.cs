using Unity.Netcode;
using UnityEngine;

public class NetworkManagerLoader : MonoBehaviour
{
    [SerializeField] private NetworkManager networkManagerPrefab;


    private void Awake()
    {
        if (NetworkManager.Singleton == null)
            Instantiate(networkManagerPrefab);
    }
}
