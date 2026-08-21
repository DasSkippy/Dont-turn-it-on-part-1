using UnityEngine;

public class GameManager : MonoBehaviour
{
    private PlayerController controller;
    private CameraController cameraController;
    public static GameManager Instance { get; private set; }

    //Arrow Puzzle
    public int correctArrows = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            ChatManager.Instance.Tellraw("Sean", "Whatup bruh!!!", MyColor.Salmon);
    }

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

    public void CheckArrow()
    {
        if (correctArrows == 6)
            FinishArrow();
    }

    private void FinishArrow()
    {
        Debug.Log("Arrow Puzzle Finished");
    }
}
