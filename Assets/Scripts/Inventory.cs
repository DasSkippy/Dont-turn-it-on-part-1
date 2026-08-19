using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string itemTitle;

    public GameObject handPrefab;
    public GameObject inventoryPrefab;
    public GameObject pickupPrefab;
}

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }
    public ItemData[] items = new ItemData[10];
    private bool isFull;

    public List<Transform> slots = new List<Transform>();

    private bool itemInHand;
    private ItemData handItemData;
    public Transform handPos;
    private int itemInHandIndex;

    public Transform dropPos;
    public float throwForce = 3f;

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
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Drop();
        }
    }

    public void Add(ItemData itemData)
    {
        if (!isFull)
        {
            for (int i = 0; i < 10; i++)
            {
                if (items[i] == null)
                {
                    items[i] = itemData;
                    isFull = CheckFull();
                    Debug.Log(items[i]);
                    PlaceInHand(itemData, i);
                    UpdateInv3D();
                    break;
                }
            }
        }
    }

    public void RemoveItem(int index)
    {
        Destroy(slots[index].GetChild(0).gameObject);
        slots[index].GetComponent<Slot>().empty = true;
        slots[index].GetComponent<Slot>().itemData = null;
        items[index] = null;
        return;
    }

    public bool CheckFull()
    {
        foreach (var item in items)
        {
            if (item == null)
                return false;
        }
        return true;
    }

    private void UpdateInv3D()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            Slot slotData = slots[i].GetComponent<Slot>();
            if (items[i] == null && slotData.empty == true)
                continue;
            else if (items[i] == null && slotData.empty == false)
            {
                Destroy(slots[i].GetChild(0).gameObject);
                slotData.empty = true;
                slotData.itemData = null;
                continue;
            }
            else if (items[i] != null && slotData.empty == true)
            {
                Instantiate(items[i].inventoryPrefab, slots[i]);
                slotData.empty = false;
                slotData.itemData = items[i];
                continue;
            }
            else if (items[i] != null && slotData.empty == false)
            {
                if (items[i] == slotData.itemData)
                    continue;
                else
                {
                    Destroy(slots[i].GetChild(0).gameObject);
                    Instantiate(items[i].inventoryPrefab, slots[i]);
                    slotData.empty = false;
                    slotData.itemData = items[i];
                    continue;
                }
            }
        }
    }

    public void PlaceInHand(ItemData itemData, int index)
    {
        RemoveFromHand();
        Instantiate(itemData.handPrefab, handPos);
        //handPos.GetComponent<Animation>().Play();
        itemInHandIndex = index;
        itemInHand = true;
        handItemData = itemData;
    }

    private void RemoveFromHand()
    {
        if(itemInHand)
        {
            Destroy(handPos.GetChild(0).gameObject);
            itemInHandIndex = -1;
            itemInHand = false;
            handItemData = null;
        }
    }

    private void Drop()
    {
        if (!itemInHand)
            return;

        GameObject drop = Instantiate(handItemData.pickupPrefab, dropPos.position, dropPos.rotation);
        drop.GetComponent<Rigidbody>().AddForce(dropPos.forward * throwForce, ForceMode.Impulse);
        RemoveItem(itemInHandIndex);
        RemoveFromHand();
    }
}
