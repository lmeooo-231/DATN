using System.Collections.Generic;
using UnityEngine;
using System;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;
    public static InventoryController Instance {get; private set;}
    Dictionary<int, int> itemsCountCache = new();
    public event Action OnInventoryChanged; //event to notify quest system (or any other system that needs to know)
    private void Awake()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        RebuildItemCounts();
    }
    public void RebuildItemCounts()
    {
        itemsCountCache.Clear();

        foreach (Transform slotTranform in inventoryPanel.transform)
        {
            Slot slot = slotTranform.GetComponent<Slot>();
            if(slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if(item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity;
                }
            }
        }
        OnInventoryChanged?.Invoke();
    }
    public Dictionary<int, int> GetItemCounts() =>  itemsCountCache;
    public bool AddItem(GameObject itemPrefab)
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>();
        if (itemToAdd == null) return false;

        //check if we have this item type in inventory
        if (itemToAdd.itemType != ItemType.Weapon && itemToAdd.itemType != ItemType.Armor)
        {
            foreach (Transform slotTransform in inventoryPanel.transform)
            {
                Slot slot = slotTransform.GetComponent<Slot>();
                if (slot != null && slot.currentItem != null)
                {
                    Item item = slot.currentItem.GetComponent<Item>();
                    if (item != null && item.ID == itemToAdd.ID)
                    {
                        item.AddToStack();
                        RebuildItemCounts();
                        return true;
                    }
                }
            }
        }

        //look for empty slot
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slot.transform, false);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                RebuildItemCounts();
                return true; // Item added successfully
            }
        }
        Debug.Log("Inventory is full!");
        return false; // Inventory is full
    }
    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData 
                { itemID = item.ID, 
                slotIndex = slotTransform.GetSiblingIndex(),
                quantity = item.quantity
                });
            }
        }
        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        // Xóa ngay lập tức các ô cũ để tránh lỗi lệch index
        while (inventoryPanel.transform.childCount > 0)
        {
            DestroyImmediate(inventoryPanel.transform.GetChild(0).gameObject);
        }

        // Tạo lại đủ số lượng ô Slot
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform, false);
        }

        // Nạp vật phẩm đã lưu vào đúng ô Slot
        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    // Thêm ", false" ở đây để vật phẩm không bị phóng to đùng
                    GameObject item = Instantiate(itemPrefab, slot.transform, false);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    Item itemComponent = item.GetComponent<Item>();
                    if(itemComponent != null && data.quantity >1)
                    {
                        itemComponent.quantity= data.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }
                    slot.currentItem = item;
                }
            }
        }
        RebuildItemCounts();
    }
    public void RemoveItemsFromInventory(int itemID, int amountToRemove)
    {
        foreach(Transform slotTranform in inventoryPanel.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTranform.GetComponent<Slot>();
            // Dùng kiểm tra != null chuẩn của Unity thay vì toán tử "?."
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null && item.ID == itemID)
                {
                    int removed = Mathf.Min(amountToRemove, item.quantity);
                    item.RemoveFromStack(removed);
                    amountToRemove -= removed;

                    if (item.quantity == 0)
                    {
                        Destroy(slot.currentItem);
                        slot.currentItem = null;
                    }
                }
            }
        }

        RebuildItemCounts();
    }
}
