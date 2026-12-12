using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClientInputController : NetworkBehaviour
{
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;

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
        jumpAction = InputSystem.actions.FindAction("Jump");

        movementController = GetComponent<ServerMovementController>();

        if (myCam != null)
            myCam.enabled = false;

        if (myAudioListener != null)
            myAudioListener.enabled = false;
    }

    void Update()
    {
        if (!IsOwner) return;

        if (!moveAction.enabled)
            moveAction.Enable();

        if (!lookAction.enabled)
            lookAction.Enable();

        if (!jumpAction.enabled)
            jumpAction.Enable();

        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector2 mouseInput = lookAction.ReadValue<Vector2>();

        bool jumpPressed = jumpAction.WasPressedThisFrame();

        SubmitMovementRequestRPC(input, mouseInput, jumpPressed);

        RotateCamera(mouseInput.y);
    }

    private void RotateCamera(float mouseY)
    {
        cameraPitch -= mouseY * cameraSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, minCameraAngle, maxCameraAngle);

        myCam.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    [Rpc(SendTo.Server)]
    void SubmitMovementRequestRPC(Vector2 input, Vector2 mouseInput, bool jumpPressed)
    {
        movementController.UpdateMovementVector(input);
        movementController.RotatePlayer(mouseInput.x);

        if (jumpPressed)
            movementController.Jump();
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
