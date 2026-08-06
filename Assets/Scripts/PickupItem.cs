using UnityEngine;
using DTIO;

public class PickupItem : MonoBehaviour, IInteractable
{
    public ItemData itemData;

    public void OnInteract()
    {
        if(!Inventory.Instance.CheckFull())
        {
            Inventory.Instance.Add(itemData);
            Destroy(gameObject);
        }
    }
}
