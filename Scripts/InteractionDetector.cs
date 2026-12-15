using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null; //Closest Interactable
    public GameObject interactionIcon;

    void Start()
    {
        interactionIcon.SetActive(false);
    }

        public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Kiểm tra an toàn chuẩn cho Unity Object thay vì dùng toán tử "?."
            if (interactableInRange != null && (interactableInRange as Object) != null)
            {
                interactableInRange.Interact();
            }
            else
            {
                interactableInRange = null;
                if (interactionIcon != null) interactionIcon.SetActive(false);
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            interactableInRange = interactable;
            interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            interactionIcon.SetActive(false);
        }
    }
}
