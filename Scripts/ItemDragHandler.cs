using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    public float minDropDistance = 2f; // Minimum distance from the player to drop the item
    public float maxDropDistance = 3f; // Maximum distance from the player to drop the item
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {

        originalParent = transform.parent;
        transform.SetParent(transform.root); // Move to the root of the hierarchy to avoid being clipped by other UI elements
        canvasGroup.blocksRaycasts = false; // Allow raycasts to pass through this item while dragging
        canvasGroup.alpha = 0.6f; // Make the item semi-transparent while dragging
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; // Move the item with the mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {

        canvasGroup.blocksRaycasts = true; // Restore raycast blocking
        canvasGroup.alpha = 1f; // Restore full opacity
        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>(); // Check if the pointer is over a slot
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponentInParent<Slot>(); // Check if the pointer is over an item, and get its parent slot
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>(); // Get the original slot of the item
        if(dropSlot != null)
        {
            //is a slot under drop point
            if(dropSlot.currentItem != null)
            {
                // slot has an item, swap items
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the original slot
            }
            else
            {
                originalSlot.currentItem = null; // Clear the original slot's current item
            }
            //move item into drop slot
            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject; // Set the current item of the drop slot to this item
        }
        else
        {
            if(!IsWithinInventory(eventData.position))
            {
                // Item is dropped outside the inventory, drop it
                DropItem(originalSlot);
            }
            else
            {
                // Item is dropped within the inventory but not on a slot, return to original slot
                transform.SetParent(originalParent);
            }
        }   
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the new slot
    }
    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition);
    }
    void DropItem(Slot originalSlot)
    {
        originalSlot.currentItem = null; // Clear the original slot's current item
        // Find player
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform == null)
        {
            Debug.LogError("Player not found in the scene.");
            return;
        }
        //random drop position
        Vector2 dropOffset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance);
        Vector2 dropPosition = (Vector2)playerTransform.position + dropOffset;
        // Instantiate the item in the world at the drop position
        GameObject droppedItem = Instantiate(gameObject, dropPosition, Quaternion.identity);
        droppedItem.GetComponent<BounceEffect>()?.StartBounce();
        // destroy the item in the inventory
        Destroy(gameObject);
    }
}

    

