
using Unity.Netcode;
using UnityEngine;

public class ServerMovementController : NetworkBehaviour
{
    private Vector2 moveInput;

    public int moveSpeed = 2;
    public float turnSpeed = 0.1f;

    void Update()
    {
        if (!IsServer) return;

        Vector3 movement = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        transform.position += movement * moveSpeed * Time.deltaTime;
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
}
