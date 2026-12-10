using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Dynamic : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform mapParent;
    public GameObject areaPrefab;
    public RectTransform playerIcon;

    [Header("Colours")]
    public Color defaultColour = Color.gray; //Areas on our map that we're not in
    public Color currentAreaColor = Color.green; //Active area colour

    [Header("Map Settings")]
    public GameObject MapBounds; //Parent of area colliders
    public PolygonCollider2D initialArea; //Initial starting area
    public float mapScale = 10f; //Adjust map size on UI

    private PolygonCollider2D[] mapAreas; //Children of MapBounds
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>(); //Map each PolygonCollider2D to corresponding RectTransform

    public static MapController_Dynamic Instance { get; set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        mapAreas = MapBounds.GetComponentsInChildren<PolygonCollider2D>();
    }
    //generate map
    public void GenerateMap(PolygonCollider2D newCurrentArea = null)
    {
        PolygonCollider2D currentArea = newCurrentArea != null ? newCurrentArea : initialArea;
        ClearMap();
        foreach (PolygonCollider2D area in mapAreas)
        {
            CreateAreaUI(area, area == currentArea);
        }
        //move player icon to current area
        MovePlayerIcon(currentArea.name);
    }
    //clear map
    private void ClearMap()
    {
        foreach (Transform child in mapParent)
        {
            Destroy(child.gameObject);
        }
        uiAreas.Clear();
    }
    private void CreateAreaUI(PolygonCollider2D area, bool isCurrent)
    {
        //instantiate areaPrefab as child of mapParent
        GameObject areaImage = Instantiate(areaPrefab, mapParent);
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>();
        //get bounds
        Bounds bounds = area.bounds;
        //scale UI img fit map and bound
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale);
        rectTransform.anchoredPosition = bounds.center * mapScale;
        //set colour based on current or  not
        areaImage.GetComponent<Image>().color = isCurrent ? currentAreaColor : defaultColour;
        // add to dictionary
        uiAreas[area.name] = rectTransform;
    }
    //update currrent area
    public void UpdateCurrentArea(string newCurrentArea)
    {
        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            area.Value.GetComponent<Image>().color = area.Key == newCurrentArea ? currentAreaColor : defaultColour;
        }
        MovePlayerIcon(newCurrentArea);
    }
    //move player icon
    private void MovePlayerIcon(string newCurrentArea)
    {
        if (uiAreas.TryGetValue(newCurrentArea, out RectTransform areaUI))
        {
            playerIcon.anchoredPosition = areaUI.anchoredPosition;
        }
        else
        {
            Debug.LogWarning($"Current area {newCurrentArea} not found in UI areas.");
        }
    }
}
