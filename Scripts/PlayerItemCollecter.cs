    using UnityEngine;

public class PlayerItemCollecter : MonoBehaviour
{
    private InventoryController inventoryController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryController = FindObjectOfType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            if (!collision.enabled) return;
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                bool itemAdded = inventoryController.AddItem(collision.gameObject);
                if (itemAdded)
                {
                    collision.enabled = false; // Khóa ngay collider để không bao giờ nhặt trùng lần 2
                    item.ShowPopUp();
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}
