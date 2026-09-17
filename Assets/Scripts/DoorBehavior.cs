using UnityEngine;
using DTIO;

public class DoorBehavior : MonoBehaviour, IInteractable
{
    private bool opened;
    public bool locked;
    private Animator myAnim;

    private void Start()
    {
        myAnim = GetComponent<Animator>();
    }

    public void OnInteract()
    {
        if (locked)
        {
            Locked();
            return;
        }
        opened = !opened;
        if (opened)
            Open();
        else if (!opened)
            Close();
    }

    private void Open()
    {
        myAnim.SetTrigger("Open");
        print("open");
    }

    private void Close()
    {
        myAnim.SetTrigger("Close");
    }

    private void Locked()
    {
        myAnim.Play("door locked", 0, 0f);
        print("locked");
    }
}
