using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class ReadyScreenUI : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private Button hostButton;
    private Button joinButton;
    private Button readyButton;
    private Label statusLabel;
    private bool isReady;
    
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
        PCReady.Ready(); // call the Ready function in the PlayerReady script
        isReady = true; // Set a local version of Ready
        statusLabel.text = "Ready - waiting for other players"; // Update the label
    }

    private void OnDisable() // remove all bindings
    {
        hostButton.clicked -= StartHost;
        joinButton.clicked -= StartClient;
        readyButton.clicked -= SetReady;
    }
}