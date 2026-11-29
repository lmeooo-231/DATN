using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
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
            //not a slot under drop point, return to original slot
            transform.SetParent(originalParent);
        }   
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the new slot
    }

}

    

