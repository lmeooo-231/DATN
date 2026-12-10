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
}
[System.Serializable]
public class ChestSaveData
{
    public string chestID;
    public bool isOpened;
}
