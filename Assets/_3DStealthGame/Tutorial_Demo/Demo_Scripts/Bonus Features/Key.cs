using UnityEngine;

namespace StealthGame
{
    public class Key : MonoBehaviour
    {
        public string KeyName = "Fire_Extinguisher";
        public bool destroyOnPickup = true;

        private PlayerInventory nearbyPlayer;

        private void Update()
        {
            if (nearbyPlayer != null && Input.GetKeyDown(KeyCode.F))
            {
                if (KeyName == "Fire_Extinguisher")
                {
                    nearbyPlayer.hasFireExtinguisher = true;
                }
                else if (KeyName == "Wall_FireAlarm")
                {
                    nearbyPlayer.hasFireAlarm = true;
                }

                Debug.Log("Found: " + KeyName);

                if (destroyOnPickup)
                {
                    Destroy(gameObject);
                }
                else
                {
                    enabled = false;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
            if (player != null)
            {
                nearbyPlayer = player;
                Debug.Log("Player ready to pick up: " + KeyName);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
            if (player != null && player == nearbyPlayer)
            {
                nearbyPlayer = null;
            }
        }
    }
}
