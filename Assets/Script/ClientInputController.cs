using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClientInputController : NetworkBehaviour
{
    // Move Input
    private InputAction moveAction;
    private Vector2 previousInput;
    private ServerMovementController movementController;

    // Rotate Input
    private InputAction lookAction;
    private Vector2 previousMouseInput;

    [SerializeField] Camera myCam;
    [SerializeField] AudioListener myAudioListener;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");

        movementController = GetComponent<ServerMovementController>();

        if (myCam != null)
            myCam.enabled = false;
        if (myAudioListener != null)
            myAudioListener.enabled = false;
    }

    void Update()
    {
        // ignore clients that don't use this instance
        if (!IsOwner) return;

        // get the current value of input
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector2 mouseInput = lookAction.ReadValue<Vector2>();

        // if there has been a change in input
        if (input != previousInput || mouseInput != previousMouseInput)
        {
            // ask server to move
            SubmitMovementRequestRPC(input, mouseInput);

            // update previous input
            previousInput = input;
            previousMouseInput = mouseInput;
        }
    }

    // RPC - Code below is executed on the server
    [Rpc(SendTo.Server)]
    void SubmitMovementRequestRPC(Vector2 input, Vector2 mouseInput)
    {
        // Requesting movement from server
        movementController.UpdateMovementVector(input, mouseInput);
    }

    // Execute this function in parent class
    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            myCam.enabled = true;
            myAudioListener.enabled = true;
        }
        base.OnNetworkSpawn();
    }
}
