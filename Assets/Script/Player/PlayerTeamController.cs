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
    [SerializeField] private GameObject readyScreen;
    [SerializeField] private GameObject classScreen;
    [SerializeField] private Camera playerCamera;

    private AudioListener playerAudioListener;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        playerTeam.OnValueChanged += UpdateScreens;
        isReady.OnValueChanged += OnReadyChanged;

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

            if (playerAudioListener != null)
                playerAudioListener.enabled = false;

            return;
        }

        if (playerCanvas != null)
            playerCanvas.SetActive(true);

        if (playerCamera != null)
            playerCamera.enabled = true;

        if (playerAudioListener != null)
            playerAudioListener.enabled = true;

        UpdateScreens(playerTeam.Value, playerTeam.Value);
    }

    public override void OnNetworkDespawn()
    {
        playerTeam.OnValueChanged -= UpdateScreens;
        isReady.OnValueChanged -= OnReadyChanged;

        if (IsServer && TeamManager.Instance != null)
            TeamManager.Instance.UnregisterPlayer(this);

        base.OnNetworkDespawn();
    }

    public void ReadyButton()
    {
        if (!IsOwner || isReady.Value) return;

        RequestReadyServerRpc();
    }

    [ServerRpc]
    private void RequestReadyServerRpc()
    {
        if (isReady.Value) return;

        if (TeamManager.Instance != null)
            TeamManager.Instance.PlayerReady(this);
    }

    private void OnReadyChanged(bool previousValue, bool newValue)
    {
        UpdateScreens(playerTeam.Value, playerTeam.Value);
    }

    private void UpdateScreens(TeamType previousValue, TeamType newValue)
    {
        if (!IsOwner) return;

        if (readyScreen != null)
            readyScreen.SetActive(!isReady.Value);

        if (classScreen != null)
            classScreen.SetActive(
                isReady.Value && playerTeam.Value == TeamType.Dentist
            );
    }
}
