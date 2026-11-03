using Unity.Netcode;
using UnityEngine;

public class ServerMovementController : NetworkBehaviour
{
    // Movement
    private Vector2 moveInput;
    private int moveSpeed = 2;
    
    // Rotation
    private Vector2 turnInput;
    private float turnSpeed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        if (IsServer)
        {
            // Mouse Movement
            transform.Rotate(Vector3.up, turnInput.x * turnSpeed * Time.deltaTime);

            // Keyboard Movement
            Vector3 movement = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
            transform.position += movement * moveSpeed * Time.deltaTime;
        }
    }

    public void UpdateMovementVector(Vector2 input, Vector2 turn)
    {
        moveInput = input;
        turnInput = turn;
    }
}
