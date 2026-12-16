using Cinemachine;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private Chest[] chests;
    private ShopNPC[] shops; // track shops in scene
    void Start()
    {
        InitializeComponents();
        LoadGame(); // Load the game state when the game starts
    }
    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>();
        hotbarController = FindObjectOfType<HotbarController>();
        chests = FindObjectsOfType<Chest>();
        shops = FindObjectsOfType<ShopNPC>();
    }
    // Update is called once per frame
    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
        playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
        mapBoundary = FindObjectOfType<CinemachineConfiner>().m_BoundingShape2D.gameObject.name,
        inventorySaveData = inventoryController.GetInventoryItems(),
        hotbarSaveData = hotbarController.GetHotbarItems(),
        chestSaveData = GetChestsState(),
        questProgressData = QuestController.Instance.activateQuests,
        handinQuestIDs = QuestController.Instance.handinQuestIDs,
        playerGold = CurrencyController.Instance.GetGold(),
        shopStates = GetShopStates(),
        currentHP = PlayerStats.Instance != null ? PlayerStats.Instance.currentHP : -1,
        currentChaos = PlayerStats.Instance != null ? PlayerStats.Instance.currentChaos : 0,
        equippedWeaponID = EquipmentController.Instance != null ? EquipmentController.Instance.GetEquippedItemID(EquipmentController.Instance.weaponSlot) : -1,
        equippedArmorID = EquipmentController.Instance != null ? EquipmentController.Instance.GetEquippedItemID(EquipmentController.Instance.armorSlot) : -1
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }
    private List<ShopInstanceData> GetShopStates()
    {
        List<ShopInstanceData> shopStates = new List<ShopInstanceData>();
        foreach(var shop in shops)
        {
            ShopInstanceData shopData = new ShopInstanceData
            {
                shopID = shop.shopID,
                stock = new List<shopItemData>()
            };
            foreach(var stockItem in shop.GetCurrentStock())
            {
                shopData.stock.Add(new shopItemData
                {
                    itemID = stockItem.itemID,
                    quantity = stockItem.quantity
                });
            }
            shopStates.Add(shopData);
        }
        return shopStates;
    }
    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }
    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            PolygonCollider2D savedBoundary = GameObject.Find(saveData.mapBoundary)?.GetComponent<PolygonCollider2D>();
            FindAnyObjectByType<CinemachineConfiner>().m_BoundingShape2D = savedBoundary;

            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            hotbarController.SetHotbarItems(saveData.hotbarSaveData);

            MapController_Manual.Instance?.HighlightArea(saveData.mapBoundary); // Highlight the saved area on the map
            MapController_Dynamic.Instance?.GenerateMap(savedBoundary); // Regenerate the map with the saved area as current
            LoadChestsState(saveData.chestSaveData); // Load the state of the chests

            LoadShopStates(saveData.shopStates);
            CurrencyController.Instance.SetGold(saveData.playerGold);

            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handinQuestIDs = saveData.handinQuestIDs;
            // Khôi phục Trang bị trước để tính đúng MaxHP và ATK
            if (EquipmentController.Instance != null)
            {
                EquipmentController.Instance.LoadEquippedItems(saveData.equippedWeaponID, saveData.equippedArmorID);
            }

            // Khôi phục HP hiện tại và độ Hỗn Loạn (Chaos)
            if (PlayerStats.Instance != null)
            {
                if (saveData.currentHP >= 0)
                {
                    PlayerStats.Instance.currentHP = Mathf.Min(saveData.currentHP, PlayerStats.Instance.maxHP);
                }
                PlayerStats.Instance.currentChaos = saveData.currentChaos;
                PlayerStats.Instance.UpdateUI();
            }
            }
            else
            {
                SaveGame(); // If no save file exists, create one with the current state
                inventoryController.SetInventoryItems(new List<InventorySaveData>()); // Initialize inventory with empty list
                hotbarController.SetHotbarItems(new List<InventorySaveData>()); // Initialize hotbar with empty list
                MapController_Manual.Instance?.HighlightArea(FindObjectOfType<CinemachineConfiner>().m_BoundingShape2D.gameObject.name); // Highlight the current area on the map
                MapController_Dynamic.Instance?.GenerateMap(); // Generate the initial map
            }
        }
    private void LoadShopStates(List<ShopInstanceData> shopStates)
    {
        if (shopStates == null) return;

        foreach(var shop in shops)
        {
            ShopInstanceData shopData = shopStates.FirstOrDefault(s => s.shopID == shop.shopID);

            if(shopData != null)
            {
                List<ShopNPC.ShopStockItem> loadedStock = new List<ShopNPC.ShopStockItem>();

                foreach (var itemData in shopData.stock)
                {
                    loadedStock.Add(new ShopNPC.ShopStockItem
                    {
                        itemID = itemData.itemID,
                        quantity = itemData.quantity
                    });
                }

                shop.SetStock(loadedStock);
            }
        }
    }

    private void LoadChestsState(List<ChestSaveData> chestState)
    {
        if (chestState == null) return;
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestState.FirstOrDefault(c => c.chestID == chest.ChestID);
            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}
