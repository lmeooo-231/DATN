using UnityEngine;

public class EquipmentController : MonoBehaviour
{
    public static EquipmentController Instance { get; private set; }

    [Header("Equipment Slots (Kéo 2 Slot trên UI vào đây)")]
    public Slot weaponSlot;
    public Slot armorSlot;

    private ItemDictionary itemDictionary;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        itemDictionary = FindAnyObjectByType<ItemDictionary>();
        RefreshEquipmentStats();
    }

    // Gọi hàm này khi người chơi dùng/mặc trang bị từ Inventory hoặc Hotbar
    public bool EquipFromInventory(Item itemToEquip, Slot sourceSlot)
    {
        if (itemToEquip == null) return false;

        Slot targetSlot = null;
        if (itemToEquip.itemType == ItemType.Weapon) targetSlot = weaponSlot;
        else if (itemToEquip.itemType == ItemType.Armor) targetSlot = armorSlot;
        else return false;

        if (targetSlot == null) return false;

        // Nếu ô trang bị đã có đồ cũ -> tháo đồ cũ trả về túi
        if (targetSlot.currentItem != null)
        {
            Item oldEquip = targetSlot.currentItem.GetComponent<Item>();
            GameObject oldPrefab = itemDictionary.GetItemPrefab(oldEquip.ID);
            Destroy(targetSlot.currentItem);
            targetSlot.currentItem = null;
            InventoryController.Instance.AddItem(oldPrefab);
        }

        // Đưa trang bị mới vào ô trang bị
        GameObject newPrefab = itemDictionary.GetItemPrefab(itemToEquip.ID);
        GameObject equippedObj = Instantiate(newPrefab, targetSlot.transform);
        equippedObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        targetSlot.currentItem = equippedObj;

        // Xóa 1 món từ ô gốc trong túi
        itemToEquip.RemoveFromStack(1);
        if (itemToEquip.quantity <= 0)
        {
            Destroy(sourceSlot.currentItem);
            sourceSlot.currentItem = null;
        }
        InventoryController.Instance.RebuildItemCounts();

        RefreshEquipmentStats();
        return true;
    }

    public void Unequip(Slot targetSlot)
    {
        if (targetSlot == null || targetSlot.currentItem == null) return;

        Item equippedItem = targetSlot.currentItem.GetComponent<Item>();
        GameObject prefab = itemDictionary.GetItemPrefab(equippedItem.ID);

        if (InventoryController.Instance.AddItem(prefab))
        {
            Destroy(targetSlot.currentItem);
            targetSlot.currentItem = null;
            RefreshEquipmentStats();
        }
    }

    public void RefreshEquipmentStats()
    {
        int totalHP = 0;
        int totalATK = 0;

        if (weaponSlot != null && weaponSlot.currentItem != null)
        {
            Item w = weaponSlot.currentItem.GetComponent<Item>();
            totalHP += w.bonusMaxHP;
            totalATK += w.bonusAttack;
        }

        if (armorSlot != null && armorSlot.currentItem != null)
        {
            Item a = armorSlot.currentItem.GetComponent<Item>();
            totalHP += a.bonusMaxHP;
            totalATK += a.bonusAttack;
        }

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.SetEquipmentBonuses(totalHP, totalATK);
        }
    }
    public int GetEquippedItemID(Slot targetSlot)
    {
        if (targetSlot != null && targetSlot.currentItem != null)
        {
            Item item = targetSlot.currentItem.GetComponent<Item>();
            if (item != null) return item.ID;
        }
        return -1;
    }

    public void LoadEquippedItems(int weaponID, int armorID)
    {
        if (itemDictionary == null) itemDictionary = FindAnyObjectByType<ItemDictionary>();

        // 1. Khôi phục Vũ khí
        if (weaponSlot != null)
        {
            if (weaponSlot.currentItem != null) Destroy(weaponSlot.currentItem);
            weaponSlot.currentItem = null;

            if (weaponID != -1 && itemDictionary != null)
            {
                GameObject wPrefab = itemDictionary.GetItemPrefab(weaponID);
                if (wPrefab != null)
                {
                    GameObject wObj = Instantiate(wPrefab, weaponSlot.transform);
                    wObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    weaponSlot.currentItem = wObj;
                }
            }
        }

        // 2. Khôi phục Áo giáp
        if (armorSlot != null)
        {
            if (armorSlot.currentItem != null) Destroy(armorSlot.currentItem);
            armorSlot.currentItem = null;

            if (armorID != -1 && itemDictionary != null)
            {
                GameObject aPrefab = itemDictionary.GetItemPrefab(armorID);
                if (aPrefab != null)
                {
                    GameObject aObj = Instantiate(aPrefab, armorSlot.transform);
                    aObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    armorSlot.currentItem = aObj;
                }
            }
        }

        // Tính lại chỉ số MaxHP và ATK sau khi mặc lại đồ
        RefreshEquipmentStats();
    }
}
