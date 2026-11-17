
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
}
