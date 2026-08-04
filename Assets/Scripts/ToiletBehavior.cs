using UnityEngine;
using DTIO;

public class ToiletBehavior : MonoBehaviour, IInteractable
{
    private Animator myAnim;
    private bool opened;

    private void Start()
    {
        myAnim = GetComponentInChildren<Animator>();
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
