using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ChatManager : NetworkBehaviour
{
    // creating an accessible instance so we can call from elsewhere
    public static ChatManager Instance { get; private set; }
    [SerializeField] private int maximumMessageLength = 100;
    [SerializeField] private int maximumDisplayedMessages = 8;

    // UI elements
    private TextField messageInput;
    private Button sendButton;
    private Label chatOutput;

    // FIFO collection of string elements
    private readonly Queue<string> messages = new();

    // Controlling Chat
    private VisualElement chatContainer;
    private VisualElement chatBlocker;

    public static bool isChatOpen { get; private set; }

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += ConnectToChatUI;
        ConnectToChatUI();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= ConnectToChatUI;
        sendButton.clicked -= SendMessage;
    }

    // chat ui is not persistent so must connect to this scene's version
    private void ConnectToChatUI(Scene scene = default, LoadSceneMode mode = default)
    {
        // remove the existing binding
        if (sendButton != null) sendButton.clicked -= SendMessage;

        // find the ui
        UIDocument[] uiDocuments = FindObjectsByType<UIDocument>(FindObjectsSortMode.None);

        // handle multiple ui documents in scene
        foreach (UIDocument uiDocument in uiDocuments)
        {
            VisualElement root = uiDocument.rootVisualElement;

            // try to access the chat elements
            chatContainer = root.Q<VisualElement>("chat-screen");
            messageInput = root.Q<TextField>("chat-input");
            sendButton = root.Q<Button>("chat-send-message");
            chatOutput = root.Q<Label>("chat-output");

            // if these are not null, we've found the correct document
            if (chatContainer == null || messageInput == null || sendButton == null || chatOutput == null) continue;

            messageInput.maxLength = maximumMessageLength;
            sendButton.clicked += SendMessage;

            chatBlocker = new VisualElement();
            chatBlocker.style.position = Position.Absolute;
            chatBlocker.style.left = 0;
            chatBlocker.style.right = 0;
            chatBlocker.style.top = 0;
            chatBlocker.style.bottom = 0;
            chatBlocker.style.backgroundColor = new Color(0, 0, 0, 0);
            chatBlocker.pickingMode = PickingMode.Position;

            chatBlocker.RegisterCallback<PointerDownEvent>(evnt =>
            {
                PCChatController.Instance?.CloseChat();
                evnt.StopPropagation();
            });

            root.Add(chatBlocker);
            chatContainer.BringToFront();

            UpdateChatOutput();
            SetChatOpen(false);

            return;
        }
    }

    public void SetChatOpen(bool open)
    {
        isChatOpen = open;

        if (chatContainer != null)
            chatContainer.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;

        if (chatBlocker != null)
            chatBlocker.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;

        if (open && messageInput != null)
            messageInput.Focus();
    }

    public void FocusChatInput()
    {
        if (messageInput != null)
            messageInput.Focus();
    }

    public void SubmitMessage()
    {
        SendMessage();
    }

    private void SendMessage()
    {
        if (!IsSpawned || messageInput == null || string.IsNullOrWhiteSpace(messageInput.value)) return;

        SendMessageRpc(messageInput.value.Trim());

        // reset the message field
        messageInput.value = "";
        messageInput.Focus();
    }

    // process messages on the server
    [Rpc(SendTo.Server)]
    private void SendMessageRpc(string message, RpcParams rpcParams = default)
    {
        // get the sender ID
        ulong senderId = rpcParams.Receive.SenderClientId;

        // find the client who sent the message
        // if null return, else assign to sender variable
        if (!NetworkManager.ConnectedClients.TryGetValue(senderId, out NetworkClient sender))
            return;

        // access the playerReady script to get the username
        PCReady pcReady = sender.PlayerObject.GetComponent<PCReady>();
        if (pcReady == null) return;

        // get the client's username
        string username = pcReady.Username.Value.ToString();
        
        // display the message
        DisplayMessageRpc($"{username}: {message}");
    }

    // multicast and send the new message to all clients
    [Rpc(SendTo.Everyone)]
    private void DisplayMessageRpc(string message)
    {
        // add message to queue
        messages.Enqueue(message);

        // remove the last element
        if (messages.Count > maximumDisplayedMessages)
        {
            messages.Dequeue();
        }

        UpdateChatOutput();
    }

    private void UpdateChatOutput()
    {
        if (chatOutput != null)
        {
            // display the new message
            chatOutput.text = string.Join("\n", messages);
        }
    }
}
