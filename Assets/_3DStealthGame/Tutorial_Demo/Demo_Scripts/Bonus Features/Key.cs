using UnityEngine;
using TMPro;

namespace StealthGame
{
    public class Key : MonoBehaviour
    {
        public string KeyName = "Fire_Extinguisher";
        public bool destroyOnPickup = true;

        [Header("Audio")]
        public AudioClip interactSound;
        [Range(0f, 1f)] public float soundVolume = 1f;

        [Header("World Space UI Prompt")]
        public GameObject promptUI;        // Drag the World Space Canvas here
        public TextMeshProUGUI promptText; // Optional: drag the TMP Text here to override text
        public string promptMessage = "Grab: F"; // Change to "Touch: F" on the alarm

        private PlayerInventory nearbyPlayer;

        private void Start()
        {
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }

            if (promptText != null && !string.IsNullOrEmpty(promptMessage))
            {
                promptText.text = promptMessage;
            }
        }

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

                // Play the specific sound assigned to this object
                if (interactSound != null)
                {
                    AudioSource.PlayClipAtPoint(interactSound, transform.position, soundVolume);
                }

                Debug.Log("Found: " + KeyName);

                // Hide prompt immediately on interaction
                if (promptUI != null)
                {
                    promptUI.SetActive(false);
                }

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
                if (promptUI != null) promptUI.SetActive(true);
                Debug.Log("Player ready to pick up: " + KeyName);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
            if (player != null && player == nearbyPlayer)
            {
                nearbyPlayer = null;
                if (promptUI != null) promptUI.SetActive(false);
            }
        }
    }
}
