using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform cameraPosition;

    private void Update()
    {
        if (cameraPosition != null)
            transform.position = cameraPosition.position;
    }
}
