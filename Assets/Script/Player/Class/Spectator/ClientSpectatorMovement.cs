using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClientSpectatorMovement : NetworkBehaviour
{
    [SerializeField] private Camera myCam;
    [SerializeField] private AudioListener myAudioListener;

    private InputAction moveAction;
    private InputAction lookAction;

    private void Awake()
    {
        myCam.enabled = false;
        myAudioListener.enabled = false;

        moveAction = new InputAction("Move", InputActionType.Value);

        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");

        lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        myCam.enabled = true;
        myAudioListener.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        moveAction.Enable();
        lookAction.Enable();
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            myCam.enabled = false;
            myAudioListener.enabled = false;

            moveAction.Disable();
            lookAction.Disable();
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        Vector2 movement = moveAction.ReadValue<Vector2>();
        Vector2 look = lookAction.ReadValue<Vector2>();

        float vertical = 0f;

        if (Keyboard.current.spaceKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.leftCtrlKey.isPressed)
            vertical -= 1f;

        ServerSpectatorMovement serverMovement = GetComponent<ServerSpectatorMovement>();

        serverMovement.UpdateMovementServerRpc(movement, vertical, look);
    }
}