using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool IsOpened { get; private set; }
    public string ChestID{ get; private set; }
    public GameObject itemPrefab; // The item to spawn when the chest is opened
    public Sprite openedSprite; // The sprite to display when the chest is opened
    
    private void Awake()
    {
        if (string.IsNullOrEmpty(ChestID))
        {
            ChestID = GlobalHelper.GenerateUniqueID(gameObject);
        }
    }

    public bool CanInteract()
    {
        return !IsOpened; // The chest can be interacted with if it is not opened
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        if(CanInteract())
        {
            //open
            OpenChest();
            Debug.Log($"Chest {ChestID} opened.");
        }
    }
    private  void OpenChest()
    {
        //SetOpened
        SetOpened(true);
        SoundEffectManager.Play("Chest"); // Play the chest open sound effect
        //DropItem
        if(itemPrefab)
        {
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            droppedItem.GetComponent<BounceEffect>()?.StartBounce();
        }

    }
    public void SetOpened(bool opened)
    {
        IsOpened = opened;
        if (IsOpened && openedSprite != null)
        {
            // Change the chest's sprite to the opened sprite
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }
    
}
