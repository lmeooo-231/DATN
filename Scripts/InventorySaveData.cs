using UnityEngine;
[System.Serializable]
public class InventorySaveData
{
    public int itemID;
    public int slotIndex;  //the index of the slot in the inventory where the item is located
    public int quantity = 1;
}
