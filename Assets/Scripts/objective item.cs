using UnityEngine;

namespace StealthGame
{
    public class ObjectiveItem : MonoBehaviour, IInteractable
    {
        // ... rest of your code stays the same

        [Header("Item Settings")]
        public string promptMessage = "[F] Pick up item"; // Change to "[F] Interact" on the 2nd item
        public bool destroyOnInteract = true; // True = pick up, False = interact in place
        public AudioClip interactSound;

        private bool isCompleted = false;

        public string GetPromptText()
        {
            return isCompleted ? "" : promptMessage;
        }

        public void Interact(PlayerInventory inventory)
        {
            if (isCompleted) return;
            isCompleted = true;

            if (interactSound != null)
            {
                AudioSource.PlayClipAtPoint(interactSound, transform.position);
            }

            // Call your existing inventory method to register this item
            // Replace "CollectItem()" with whatever method your PlayerInventory uses
            if (inventory != null)
            {
                inventory.SendMessage("AddItem", SendMessageOptions.DontRequireReceiver);
            }

            if (destroyOnInteract)
            {
                Destroy(gameObject);
            }
        }
    }
}
