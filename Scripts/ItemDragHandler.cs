using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    public float minDropDistance = 2f; // Minimum distance from the player to drop the item
    public float maxDropDistance = 3f; // Maximum distance from the player to drop the item

    private InventoryController inventoryController;
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        inventoryController = InventoryController.Instance;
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
                Item draggedItem = GetComponent<Item>();
                // Chặn không cho kéo thả sai loại đồ vào ô Vũ khí / Giáp
                if (EquipmentController.Instance != null)
                {
                    if (dropSlot == EquipmentController.Instance.weaponSlot && draggedItem.itemType != ItemType.Weapon)
                    {
                        transform.SetParent(originalParent);
                        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                        return;
                    }
                    if (dropSlot == EquipmentController.Instance.armorSlot && draggedItem.itemType != ItemType.Armor)
                    {
                        transform.SetParent(originalParent);
                        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                        return;
                    }
                }
                Item targetItem = dropSlot.currentItem.GetComponent<Item>();

                if(draggedItem.ID == targetItem.ID)
                {
                    targetItem.AddToStack(draggedItem.quantity);
                    originalSlot.currentItem = null;
                    Destroy(gameObject);
                }
                else
                {
                    // slot has an item, swap items
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the original slot
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject; // Set the current item of the drop slot to this item
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the new slot
                }
            }
            else
            {
                originalSlot.currentItem = null; // Clear the original slot's current item
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject; // Set the current item of the drop slot to this item
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the new slot
            }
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
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Reset position of the item in the new slot
            }
        }   
    }
    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition);
    }
    void DropItem(Slot originalSlot)
    {
        Item item = GetComponent<Item>();
        int quantity = item.quantity;

        if(quantity > 1)
        {
            item.RemoveFromStack();

            transform.SetParent(originalParent);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            quantity = 1;
        }
        else
        {
            originalSlot.currentItem = null; // Clear the original slot's current item
        }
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
        GameObject dropItem = Instantiate(gameObject, dropPosition, Quaternion.identity);
        Item droppedItem = dropItem.GetComponent<Item>();
        droppedItem.quantity = 1;
        droppedItem.GetComponent<BounceEffect>()?.StartBounce();
        // destroy the item in the inventory
        if(quantity <= 1 && originalSlot.currentItem == null)
        {
            Destroy(gameObject);
        }
        InventoryController.Instance.RebuildItemCounts();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            SplitStack();
        }
        // Nhấp đúp chuột trái để Mặc / Tháo trang bị hoặc Uống thuốc (tránh trùng nút Split chuột phải)
        if (eventData.button != PointerEventData.InputButton.Left || eventData.clickCount != 2) return;

        Item item = GetComponent<Item>();
        Slot currentSlot = GetComponentInParent<Slot>();
        if (item == null || currentSlot == null) return;

        // 1. Nếu đang nằm trong ô Trang bị -> Nhấp đúp chuột trái để THÁO về túi đồ
        if (EquipmentController.Instance != null &&
           (currentSlot == EquipmentController.Instance.weaponSlot || currentSlot == EquipmentController.Instance.armorSlot))
        {
            EquipmentController.Instance.Unequip(currentSlot);
            return;
        }

        // 2. Nếu là Vũ khí hoặc Giáp trong túi -> Nhấp đúp chuột trái để MẶC lên người
        if (item.itemType == ItemType.Weapon || item.itemType == ItemType.Armor)
        {
            EquipmentController.Instance?.EquipFromInventory(item, currentSlot);
            SoundEffectManager.Play("Equip");
            return;
        }

        // 3. Nếu là Thuốc hồi máu -> Nhấp đúp chuột trái để UỐNG hồi HP
        if (item.itemType == ItemType.Consumable && item.healAmount > 0)
        {
            if (PlayerStats.Instance != null && PlayerStats.Instance.currentHP < PlayerStats.Instance.maxHP)
            {
                PlayerStats.Instance.Heal(item.healAmount);
                SoundEffectManager.Play("Drink");
                item.RemoveFromStack(1);
                if (item.quantity <= 0)
                {
                    Destroy(gameObject);
                    currentSlot.currentItem = null;
                }
                InventoryController.Instance?.RebuildItemCounts();
            }
        }
    }
    private void SplitStack()
    {
        Item item = GetComponent<Item>();
        if (item == null || item.quantity <= 1) return;

        int splitAmount = item.quantity / 2;
        if (splitAmount <= 0) return;

        item.RemoveFromStack(splitAmount);

        GameObject newItem = item.CloneItem(splitAmount);

        if (inventoryController == null || newItem == null) return;

        foreach(Transform slotTransform in inventoryController.inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if(slot != null && slot.currentItem == null)
            {
                slot.currentItem = newItem;
                newItem.transform.SetParent(slot.transform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                return;
            }
        }
        //no empty slot - return to stack
        item.AddToStack(splitAmount);
        Destroy(newItem);
    }
    
}

    

