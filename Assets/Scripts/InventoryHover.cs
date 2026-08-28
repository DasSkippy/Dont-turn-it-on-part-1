using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryHover : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask inventoryItemMask;

    private Collider currentCollider;

    private void Update()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, inventoryItemMask))
        {
            if (hit.collider != currentCollider)
            {
                if (currentCollider != null)
                    Deactivate(currentCollider);

                currentCollider = hit.collider;
                Activate(currentCollider);
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                OnItemClicked(hit.collider);
            }
        }
        else
        {
            if (currentCollider != null)
            {
                Deactivate(currentCollider);
                currentCollider = null;
            }
        }
    }

    private void Deactivate(Collider collider)
    {
        collider.GetComponentInChildren<Outline>().enabled = false;
        collider.GetComponentInChildren<Animator>()?.SetTrigger("Deactivate");
    }

    private void Activate(Collider collider)
    {
        collider.GetComponentInChildren<Outline>().enabled = true;
        collider.GetComponentInChildren<Animator>()?.SetTrigger("Activate");
    }

    private void OnItemClicked(Collider collider)
    {
        Slot slot = collider.GetComponentInParent<Slot>();

        FindFirstObjectByType<InventoryManager>().CloseInventory();

        Inventory.Instance.PlaceInHand(
            slot.itemData,
            slot.index
        );
    }
}