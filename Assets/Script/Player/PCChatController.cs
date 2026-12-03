using UnityEngine;
using UnityEngine.InputSystem;

public class PCChatController : MonoBehaviour
{
    public static PCChatController Instance { get; private set; }

    private bool previousCursorVisible;
    private CursorLockMode previousCursorLockMode;

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (!ChatManager.isChatOpen && Keyboard.current.tKey.wasPressedThisFrame)
            OpenChat();

        if (ChatManager.isChatOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseChat();

        if (ChatManager.isChatOpen && Keyboard.current.enterKey.wasPressedThisFrame)
            ChatManager.Instance.SubmitMessage();
    }

    private void OpenChat()
    {
        if (ChatManager.Instance == null) return;

        previousCursorVisible = Cursor.visible;
        previousCursorLockMode = Cursor.lockState;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        ChatManager.Instance.SetChatOpen(true);
    }

    public void CloseChat()
    {
        if (ChatManager.Instance == null) return;

        ChatManager.Instance.SetChatOpen(false);

        Cursor.visible = previousCursorVisible;
        Cursor.lockState = previousCursorLockMode;
    }
}