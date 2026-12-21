using Unity.Netcode;
using UnityEngine;

public class ServerSpectatorMovement : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float lookSensitivity = 0.15f;
    [SerializeField] private float maxPitch = 90f;

    [SerializeField] private Transform cameraPivot;

    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackRange = 100f;
    [SerializeField] private float attackCooldown = 1f;

    private float pitch;
    private float nextAttackTime;

    private Vector2 movementInput;
    private float verticalInput;

    private NetworkVariable<float> syncedPitch = new NetworkVariable<float>(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        syncedPitch.OnValueChanged += OnPitchChanged;
        ApplyPitch(syncedPitch.Value);
    }

    public override void OnNetworkDespawn()
    {
        syncedPitch.OnValueChanged -= OnPitchChanged;
    }

    [ServerRpc]
    public void UpdateMovementServerRpc(Vector2 movement, float vertical, Vector2 look)
    {
        if (!IsServer) return;

        movementInput = Vector2.ClampMagnitude(movement, 1f);
        verticalInput = Mathf.Clamp(vertical, -1f, 1f);

        transform.Rotate(Vector3.up * look.x * lookSensitivity);

        pitch -= look.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        syncedPitch.Value = pitch;
    }

    private void Update()
    {
        if (!IsServer) return;

        Vector3 movement = transform.forward * movementInput.y + transform.right * movementInput.x + Vector3.up * verticalInput;

        transform.position += movement * moveSpeed * Time.deltaTime;
    }

    private void OnPitchChanged(float previous, float current)
    {
        ApplyPitch(current);
    }

    private void ApplyPitch(float value)
    {
        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(value, 0f, 0f);
    }
}
