using UnityEngine;
using DTIO;

public class DrawerBehavior : MonoBehaviour, IInteractable
{
    private bool opened;
    private Animator myAnim;

    private void Start()
    {
        myAnim = GetComponent<Animator>();
    }

    public void OnInteract()
    {
        opened = !opened;

        if(opened)
        {
            Open();
        } else if (!opened)
        {
            Close();
        }
    }

    private void Open()
    {
        myAnim.SetTrigger("Open");
    }

    private void Close()
    {
        myAnim.SetTrigger("Close");
    }
}
