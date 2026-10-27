using Unity.Netcode;
using UnityEngine;

public class ServerMovementController : NetworkBehaviour
{
    private Vector2 currentDir;
    private int moveSpeed = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        if (IsServer)
        {
            Vector3 dirVector = new Vector3(currentDir.x, 0, currentDir.y);
            Vector3 movement = dirVector * moveSpeed * Time.deltaTime;
            transform.position += movement;
            // Rotate player character
            if (dirVector != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dirVector);
        }
    }

    public void UpdateMovementVector(Vector2 input)
    {
        currentDir = input;
    }
}
