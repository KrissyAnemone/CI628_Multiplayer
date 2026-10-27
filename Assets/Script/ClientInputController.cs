using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClientInputController : NetworkBehaviour
{
    private InputAction moveAction;
    private Vector2 previousInput;
    private ServerMovementController movementController;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");

        movementController = GetComponent<ServerMovementController>();
    }

    void Update()
    {
        // ignore clients that don't use this instance
        if (!IsOwner) return;

        // get the current value of input
        Vector2 input = moveAction.ReadValue<Vector2>();

        // if there has been a change in input
        if (input != previousInput)
        {
            // ask server to move
            SubmitMovementRequestRPC(input);

            // update previous input
            previousInput = input;
        }
    }

    // RPC - Code below is executed on the server
    [Rpc(SendTo.Server)]
    void SubmitMovementRequestRPC(Vector2 input)
    {
        // Requesting movement from server
        movementController.UpdateMovementVector(input);
    }
}
