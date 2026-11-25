using UnityEngine;

namespace StealthGame
{
    public class Door : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            CheckAndOpen(other.gameObject);
        }

        private void OnCollisionEnter(Collision other)
        {
            CheckAndOpen(other.gameObject);
        }

        private void CheckAndOpen(GameObject hitObject)
        {
            PlayerInventory player = hitObject.GetComponentInParent<PlayerInventory>();

            if (player != null && player.HasAllItems())
            {
                Debug.Log("Door unlocked!");
                Destroy(gameObject);
            }
        }
    }
}


