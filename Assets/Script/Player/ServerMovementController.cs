using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ServerMovementController : NetworkBehaviour
{
    private Vector2 moveInput;

    private CharacterController characterController;

    public int moveSpeed = 2;
    public float turnSpeed = 0.1f;

    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;

    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (!IsServer) return;

        Vector3 movement = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        movement *= moveSpeed;

        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        movement.y = verticalVelocity;

        characterController.Move(movement * Time.deltaTime);
    }

    public void UpdateMovementVector(Vector2 input)
    {
        moveInput = input;
    }

    public void RotatePlayer(float mouseX)
    {
        if (!IsServer) return;

        transform.Rotate(Vector3.up, mouseX * turnSpeed);
    }

    public void Jump()
    {
        if (!IsServer) return;
        if (!characterController.isGrounded) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
