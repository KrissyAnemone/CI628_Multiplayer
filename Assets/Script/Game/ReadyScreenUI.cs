using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class ReadyScreenUI : MonoBehaviour
{
    // Ready Screen
    [SerializeField] private UIDocument uiDocument;
    private Button hostButton;
    private Button joinButton;
    private Button readyButton;
    private Label statusLabel;
    private bool isReady;

    // Username
    private TextField usernameInput;
    private Button setUsername;
    private VisualElement usernameRow;
    
    private void OnEnable()
    {
        // Find all required UI elements
        VisualElement root = uiDocument.rootVisualElement;
        hostButton = root.Q<Button>("host-button");
        joinButton = root.Q<Button>("join-button");
        readyButton = root.Q<Button>("ready-button");
        statusLabel = root.Q<Label>("status-label");
        
        // Bind Functions to their Clicked events
        hostButton.clicked += StartHost;
        joinButton.clicked += StartClient;
        readyButton.clicked += SetReady;

        // Assign username variables
        usernameInput = root.Q<TextField>("username-input");
        setUsername = root.Q<Button>("set-username");
        usernameRow = root.Q<VisualElement>("username-row");

        // Max length
        usernameInput.maxLength = 16;

        // Bind function to button
        setUsername.clicked += SetUsername;

        usernameRow.style.display = DisplayStyle.None;
    }

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += ClientConnected;
    }

    private void Update()
    {
        // Booleans for current game/network state
        bool started = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        bool playerExists = started && NetworkManager.Singleton.IsConnectedClient && NetworkManager.Singleton.LocalClient.PlayerObject != null;
        
        // Control the visibility of the buttons based on game/network state
        hostButton.SetEnabled(!started);
        joinButton.SetEnabled(!started);
        readyButton.SetEnabled(playerExists && !isReady);
    }

    private void StartHost() // Start a new game as the host
    {
        NetworkManager.Singleton.StartHost();
        statusLabel.text = "Host started";
    }

    private void StartClient() // Join an existing game
    {
        NetworkManager.Singleton.StartClient();
        statusLabel.text = "Joining host...";
    }

    private void SetReady()
    {
        NetworkObject player = NetworkManager.Singleton.LocalClient.PlayerObject;
        PCReady PCReady = player.GetComponent<PCReady>();

        // Call the Ready function in the PlayerReady script
        PCReady.Ready();
        isReady = true;
        statusLabel.text = "Ready - waiting for other players";
    }

    private void ClientConnected(ulong clientId)
    {
        if (clientId == NetworkManager.Singleton.LocalClientId)
            usernameRow.style.display = DisplayStyle.Flex;
    }

    private void SetUsername()
    {
        NetworkManager networkManager = NetworkManager.Singleton;

        PCReady pcReady = networkManager.LocalClient.PlayerObject.GetComponent<PCReady>();

        pcReady.SetUsername(usernameInput.value);
        setUsername.text = "Name Set";
    }

    private void OnDisable()
    {
        hostButton.clicked -= StartHost;
        joinButton.clicked -= StartClient;
        readyButton.clicked -= SetReady;
        setUsername.clicked -= SetUsername;
        NetworkManager.Singleton.OnClientConnectedCallback -= ClientConnected;
    }
}