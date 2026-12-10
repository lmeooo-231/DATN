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
        chestSaveData = GetChestsState()
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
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
