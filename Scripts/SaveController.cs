using Cinemachine;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private Chest[] chests;
    private ShopNPC[] shops;

    void Start()
    {
        InitializeComponents();
        LoadGame();
    }

    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>();
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        shops = FindObjectsByType<ShopNPC>(FindObjectsSortMode.None);
    }

    public void SaveGame()
    {
        InitializeComponents();

        var confiner = FindAnyObjectByType<CinemachineConfiner>();
        string boundaryName = (confiner != null && confiner.m_BoundingShape2D != null)
            ? confiner.m_BoundingShape2D.gameObject.name
            : "";

        SaveData existingData = File.Exists(saveLocation)
            ? JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation))
            : null;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        SaveData saveData = new SaveData
        {
            currentSceneName = SceneManager.GetActiveScene().name,
            playerPosition = player != null ? player.transform.position : Vector3.zero,
            mapBoundary = boundaryName,
            inventorySaveData = inventoryController != null ? inventoryController.GetInventoryItems() : new List<InventorySaveData>(),
            hotbarSaveData = hotbarController != null ? hotbarController.GetHotbarItems() : new List<InventorySaveData>(),
            chestSaveData = MergeChestsState(existingData?.chestSaveData),
            questProgressData = QuestController.Instance != null ? QuestController.Instance.activateQuests : new List<QuestProgress>(),
            handinQuestIDs = QuestController.Instance != null ? QuestController.Instance.handinQuestIDs : new List<string>(),
            playerGold = CurrencyController.Instance != null ? CurrencyController.Instance.GetGold() : 0,
            shopStates = MergeShopStates(existingData?.shopStates),
            currentHP = PlayerStats.Instance != null ? PlayerStats.Instance.currentHP : -1,
            currentChaos = PlayerStats.Instance != null ? PlayerStats.Instance.currentChaos : 0,
            equippedWeaponID = EquipmentController.Instance != null ? EquipmentController.Instance.GetEquippedItemID(EquipmentController.Instance.weaponSlot) : -1,
            equippedArmorID = EquipmentController.Instance != null ? EquipmentController.Instance.GetEquippedItemID(EquipmentController.Instance.armorSlot) : -1
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        Debug.Log($"[SAVE OK] Scene: {saveData.currentSceneName} | Gold: {saveData.playerGold} | HP: {saveData.currentHP}");
    }

    private List<ChestSaveData> MergeChestsState(List<ChestSaveData> oldStates)
    {
        Dictionary<string, bool> chestDict = new Dictionary<string, bool>();
        if (oldStates != null)
        {
            foreach (var c in oldStates) chestDict[c.chestID] = c.isOpened;
        }
        foreach (Chest chest in chests)
        {
            chestDict[chest.ChestID] = chest.IsOpened;
        }

        List<ChestSaveData> merged = new List<ChestSaveData>();
        foreach (var kvp in chestDict)
        {
            merged.Add(new ChestSaveData { chestID = kvp.Key, isOpened = kvp.Value });
        }
        return merged;
    }

    private List<ShopInstanceData> MergeShopStates(List<ShopInstanceData> oldStates)
    {
        Dictionary<string, ShopInstanceData> shopDict = new Dictionary<string, ShopInstanceData>();
        if (oldStates != null)
        {
            foreach (var s in oldStates) shopDict[s.shopID] = s;
        }
        foreach (var currentShop in GetShopStates())
        {
            shopDict[currentShop.shopID] = currentShop;
        }
        return shopDict.Values.ToList();
    }

    private List<ShopInstanceData> GetShopStates()
    {
        List<ShopInstanceData> shopStates = new List<ShopInstanceData>();
        foreach (var shop in shops)
        {
            ShopInstanceData shopData = new ShopInstanceData
            {
                shopID = shop.shopID,
                stock = new List<shopItemData>()
            };
            foreach (var stockItem in shop.GetCurrentStock())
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

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            if (!string.IsNullOrEmpty(saveData.currentSceneName) &&
                saveData.currentSceneName != SceneManager.GetActiveScene().name)
            {
                SceneManager.sceneLoaded += OnSavedSceneLoaded;
                SceneManager.LoadScene(saveData.currentSceneName);
                return;
            }

            ApplyLoadedData(saveData);
        }
                else
        {
            // 1. Tạo các ô Slot trống trên giao diện Túi đồ & Hotbar
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
            hotbarController.SetHotbarItems(new List<InventorySaveData>());

            // 2. Đặt sẵn tọa độ khởi đầu ở DreamWorld (thay 0f, 0f bằng tọa độ bạn muốn)
            Vector2 dreamStartPos = new Vector2(0f, 0f);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) player.transform.position = dreamStartPos;

            // 3. Lưu lại file save đầu tiên với điểm xuất phát là DreamWorld
            SaveGame();
            SaveData initialData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            initialData.currentSceneName = "DreamWorld";
            initialData.playerPosition = dreamStartPos;
            File.WriteAllText(saveLocation, JsonUtility.ToJson(initialData));

            // 4. Tự động chuyển thẳng sang DreamWorld ngay lập tức
            SceneSpawnManager.NextSpawnPosition = dreamStartPos;
            SceneSpawnManager.HasPendingSpawn = true;
            SceneManager.sceneLoaded += OnSavedSceneLoaded;
            SceneManager.LoadScene("DreamWorld");
        }

    }

    private void OnSavedSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSavedSceneLoaded;
        StartCoroutine(ApplyDataNextFrame());
    }

    private System.Collections.IEnumerator ApplyDataNextFrame()
    {
        yield return null;
        if (File.Exists(saveLocation))
        {
            InitializeComponents();
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            ApplyLoadedData(saveData);
        }
    }

    private void ApplyLoadedData(SaveData saveData)
    {
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        shops = FindObjectsByType<ShopNPC>(FindObjectsSortMode.None);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = saveData.playerPosition;
            var playerInput = player.GetComponent<UnityEngine.InputSystem.PlayerInput>();
            if (playerInput != null) playerInput.ActivateInput();
        }

        if (inventoryController != null) inventoryController.SetInventoryItems(saveData.inventorySaveData);
        if (hotbarController != null) hotbarController.SetHotbarItems(saveData.hotbarSaveData);

        LoadChestsState(saveData.chestSaveData);
        LoadShopStates(saveData.shopStates);

        if (CurrencyController.Instance != null)
        {
            CurrencyController.Instance.SetGold(saveData.playerGold);
        }

        if (EquipmentController.Instance != null)
        {
            EquipmentController.Instance.LoadEquippedItems(saveData.equippedWeaponID, saveData.equippedArmorID);
        }

        if (PlayerStats.Instance != null)
        {
            if (saveData.currentHP >= 0)
            {
                PlayerStats.Instance.currentHP = Mathf.Min(saveData.currentHP, PlayerStats.Instance.maxHP);
            }
            PlayerStats.Instance.currentChaos = saveData.currentChaos;
            PlayerStats.Instance.UpdateUI();
        }

        // Lọc an toàn các Quest bị null ScriptableObject sau khi khởi động lại Unity
        if (QuestController.Instance != null)
        {
            List<QuestProgress> validQuests = saveData.questProgressData != null
                ? saveData.questProgressData.Where(q => q != null && q.quest != null).ToList()
                : new List<QuestProgress>();

            QuestController.Instance.LoadQuestProgress(validQuests);
            QuestController.Instance.handinQuestIDs = saveData.handinQuestIDs ?? new List<string>();
        }

        // Cập nhật Camera Confiner và Minimap
        PolygonCollider2D savedBoundary = !string.IsNullOrEmpty(saveData.mapBoundary)
            ? GameObject.Find(saveData.mapBoundary)?.GetComponent<PolygonCollider2D>()
            : null;

        var confiner = FindAnyObjectByType<CinemachineConfiner>();
        if (confiner != null && savedBoundary != null)
        {
            confiner.m_BoundingShape2D = savedBoundary;
            confiner.InvalidatePathCache();
        }

        MapController_Manual.Instance?.HighlightArea(saveData.mapBoundary);
        MapController_Dynamic.Instance?.RefreshMapForNewScene(savedBoundary);
        PauseController.SetPause(false);
    }

        private void LoadShopStates(List<ShopInstanceData> shopStates)
    {
        if (shopStates == null) return;
        foreach (var shop in shops)
        {
            ShopInstanceData shopData = shopStates.FirstOrDefault(s => s.shopID == shop.shopID);
            if (shopData != null)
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
