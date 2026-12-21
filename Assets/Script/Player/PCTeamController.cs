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

    public NetworkVariable<bool> isReady = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [SerializeField] private GameObject playerCanvas;
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject classScreen;
    [SerializeField] private Camera playerCamera;

    [SerializeField] private GameObject[] prefabClass;

    private AudioListener playerAudioListener;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>(true);

        if (playerCamera != null)
        {
            playerAudioListener = playerCamera.GetComponent<AudioListener>();

            if (playerAudioListener != null)
                playerAudioListener.enabled = false;
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        playerTeam.OnValueChanged += UpdateScreens;

        if (playerCamera != null)
            playerAudioListener = playerCamera.GetComponent<AudioListener>();

        if (IsServer && TeamManager.Instance != null)
            TeamManager.Instance.RegisterPlayer(this);

        if (!IsOwner)
        {
            if (playerCanvas != null)
                playerCanvas.SetActive(false);

            if (playerCamera != null)
                playerCamera.enabled = false;

            return;
        }

        if (playerCanvas != null)
            playerCanvas.SetActive(true);

        if (playerCamera != null)
            playerCamera.enabled = true;

        UpdateScreens(playerTeam.Value, playerTeam.Value);
    }

    public override void OnNetworkDespawn()
    {
        playerTeam.OnValueChanged -= UpdateScreens;

        if (IsServer && TeamManager.Instance != null)
            TeamManager.Instance.UnregisterPlayer(this);

        base.OnNetworkDespawn();
    }

    private void UpdateScreens(TeamType previousValue, TeamType newValue)
    {
        if (!IsOwner) return;

        if (loadingScreen != null)
            loadingScreen.SetActive(playerTeam.Value == TeamType.None);

        if (classScreen != null)
            classScreen.SetActive(playerTeam.Value == TeamType.Dentist);
    }

    public void RequestDentist(int classIndex)
    {
        if (!IsOwner) return;

        RequestDentistRpc(classIndex);
    }

    [Rpc(SendTo.Server)]
    private void RequestDentistRpc(int classIndex, RpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        Transform spawnPoint = TeamManager.Instance.GetDentistSpawnPoint(clientId);

        if (spawnPoint == null) return;

        Vector3 spawnPosition = spawnPoint.position;
        Quaternion spawnRotation = spawnPoint.rotation;

        GameObject dentistInstance = Instantiate(prefabClass[classIndex]);

        NetworkObject newDentist = dentistInstance.GetComponent<NetworkObject>();

        if (newDentist == null)
        {
            Destroy(dentistInstance);
            return;
        }

        CombatTeamController combatTeam = newDentist.GetComponent<CombatTeamController>();

        if (combatTeam == null)
        {
            Destroy(dentistInstance);
            return;
        }

        combatTeam.playerTeam.Value = TeamType.Dentist;

        GetComponent<NetworkObject>().Despawn(true);

        newDentist.transform.SetPositionAndRotation(spawnPosition, spawnRotation);

        newDentist.SpawnAsPlayerObject(clientId);

        //Debug.Log("Dentist class " + classIndex + " spawned for client: " + clientId);
    }
}