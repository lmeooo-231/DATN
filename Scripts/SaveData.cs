using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public string mapBoundary; // the boundary of the map, could be a string representation of a polygon or a set of coordinates
    public List<InventorySaveData> inventorySaveData; // array of inventory items, each with its own save data
    public List<InventorySaveData> hotbarSaveData;
    public List<ChestSaveData> chestSaveData; // array of chests, each with its own save data
    public List<QuestProgress> questProgressData;
    public List<string> handinQuestIDs;
    
    public int playerGold;
    public List<ShopInstanceData> shopStates = new();
    public int currentHP = -1;
    public int currentChaos = 0;
    public int equippedWeaponID = -1;
    public int equippedArmorID = -1;
    public string currentSceneName;
}
[System.Serializable]
public class ChestSaveData
{
    public string chestID;
    public bool isOpened;
}
[System.Serializable]
public class ShopInstanceData
{
    public string shopID;
    public List<shopItemData> stock = new();
}
[System.Serializable]
public class shopItemData
{
    public int itemID;
    public int quantity;
}