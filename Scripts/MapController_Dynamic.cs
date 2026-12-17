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
    public Color defaultColour = Color.gray;
    public Color currentAreaColour = Color.green;

    [Header("Map Settings")]
    public GameObject MapBounds;
    public PolygonCollider2D initialArea;
    public float mapScale = 10f;

    private PolygonCollider2D[] mapAreas;
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>();

    public static MapController_Dynamic Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RefreshMapForNewScene(PolygonCollider2D specificArea = null)
    {
        GameObject newMapBounds = GameObject.Find("MapBounds");
        if (newMapBounds != null)
        {
            MapBounds = newMapBounds;
        }
        GenerateMap(specificArea);
    }

    public void GenerateMap(PolygonCollider2D newCurrentArea = null)
    {
        if (MapBounds == null) return;

        mapAreas = MapBounds.GetComponentsInChildren<PolygonCollider2D>();
        ClearMap();

        if (mapAreas == null || mapAreas.Length == 0) return;

        PolygonCollider2D targetArea = newCurrentArea != null ? newCurrentArea : mapAreas[0];

        foreach (PolygonCollider2D area in mapAreas)
        {
            CreateAreaUI(area, area == targetArea);
        }

        MovePlayerIcon(targetArea.name);
    }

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
        GameObject areaImage = Instantiate(areaPrefab, mapParent);
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>();

        Bounds bounds = area.bounds;
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale);
        rectTransform.anchoredPosition = bounds.center * mapScale;

        areaImage.GetComponent<Image>().color = isCurrent ? currentAreaColour : defaultColour;
        uiAreas[area.name] = rectTransform;
    }

    public void UpdateCurrentArea(string newCurrentArea)
    {
        if (!uiAreas.ContainsKey(newCurrentArea)) return;

        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            area.Value.GetComponent<Image>().color = area.Key == newCurrentArea ? currentAreaColour : defaultColour;
        }
        MovePlayerIcon(newCurrentArea);
    }

    private void MovePlayerIcon(string newCurrentArea)
    {
        if (uiAreas.TryGetValue(newCurrentArea, out RectTransform areaUI))
        {
            playerIcon.anchoredPosition = areaUI.anchoredPosition;
        }
    }
}
