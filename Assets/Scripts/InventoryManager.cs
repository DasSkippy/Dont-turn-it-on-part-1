using UnityEngine;
using UnityEngine.Playables;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;

    private GameManager gameManager;
    private bool opened;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            opened = !opened;

            if (opened)
                OpenInventory();
            else
                CloseInventory();
        }

        if (director.time < 0f)
        {
            director.time = 0f;
            director.Pause();
        }
    }

    private void OpenInventory()
    {
        opened = true;
        director.Play();

        if (director.playableGraph.IsValid())
            director.playableGraph.GetRootPlayable(0).SetSpeed(1);

        gameManager.Freeze();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseInventory()
    {
        opened = false;
        director.Play();

        if (director.playableGraph.IsValid())
            director.playableGraph.GetRootPlayable(0).SetSpeed(-1);

        gameManager.UnFreeze();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}