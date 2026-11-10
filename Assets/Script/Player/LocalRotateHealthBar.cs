using UnityEngine;

public class LocalRotateHealthBar : MonoBehaviour
{
    private Camera localCam;

    private void LateUpdate()
    {
        localCam = Camera.main;

        if (localCam == null) return;

        Vector3 direction = transform.position - localCam.transform.position;
        direction.y = 0f;

        transform.rotation = Quaternion.LookRotation(direction);
    }
}
