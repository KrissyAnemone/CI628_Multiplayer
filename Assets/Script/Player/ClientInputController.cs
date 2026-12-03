using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClientInputController : NetworkBehaviour
{
    private InputAction moveAction;
    private InputAction lookAction;

    private ServerMovementController movementController;

    [SerializeField] private Camera myCam;
    [SerializeField] private AudioListener myAudioListener;

    [SerializeField] private float cameraSensitivity = 0.1f;
    [SerializeField] private float minCameraAngle = -80f;
    [SerializeField] private float maxCameraAngle = 80f;

    private float cameraPitch;

    private void Awake()
    {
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
        if (!IsOwner) return;
        if (ChatManager.isChatOpen) return;

        if (moveAction.enabled == false)
            moveAction.Enable();
        if (lookAction.enabled == false)
            lookAction.Enable();

        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector2 mouseInput = lookAction.ReadValue<Vector2>();

        SubmitMovementRequestRPC(input, mouseInput);

        RotateCamera(mouseInput.y);
    }

    private void RotateCamera(float mouseY)
    {
        cameraPitch -= mouseY * cameraSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, minCameraAngle, maxCameraAngle);

        myCam.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    [Rpc(SendTo.Server)]
    void SubmitMovementRequestRPC(Vector2 input, Vector2 mouseInput)
    {
        movementController.UpdateMovementVector(input);
        movementController.RotatePlayer(mouseInput.x);
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            myCam.enabled = true;
            myAudioListener.enabled = true;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        base.OnNetworkSpawn();
    }
}
