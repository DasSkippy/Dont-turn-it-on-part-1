using UnityEngine;

public class GameManager : MonoBehaviour
{
    private PlayerController controller;
    private CameraController cameraController;

    private void Start()
    {
        controller = FindFirstObjectByType<PlayerController>();
        cameraController = FindFirstObjectByType<CameraController>();
    }

    public void Freeze()
    {
        controller.freeze = true;
        cameraController.freeze = true;
    }

    public void UnFreeze()
    {
        controller.freeze = false;
        cameraController.freeze = false;
    }
}
