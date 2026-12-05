using UnityEngine;

namespace StealthGame
{
    public class ChairSlide : MonoBehaviour
    {
        [Header("Slide Settings")]
        [Tooltip("Direction and distance the chair slides in local space (e.g., Z = -0.6 slides backward)")]
        public Vector3 slideOffset = new Vector3(0f, 0f, -0.6f);
        public float slideSpeed = 4f;

        [Header("Audio (Optional)")]
        public AudioClip slideSound;
        [Range(0f, 1f)] public float volume = 0.8f;

        private bool hasSlid = false;
        private bool isSliding = false;
        private Vector3 startPosition;
        private Vector3 targetPosition;

        private void Start()
        {
            startPosition = transform.localPosition;
            targetPosition = startPosition + slideOffset;
        }

        private void Update()
        {
            if (!isSliding) return;

            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * slideSpeed);

            // Stop updating once it reaches the destination
            if (Vector3.Distance(transform.localPosition, targetPosition) < 0.005f)
            {
                transform.localPosition = targetPosition;
                isSliding = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasSlid) return;

            // Checks if the object entering the trigger belongs to the Player
            if (other.GetComponentInParent<PlayerInventory>() != null || other.CompareTag("Player"))
            {
                hasSlid = true;
                isSliding = true;

                if (slideSound != null)
                {
                    AudioSource.PlayClipAtPoint(slideSound, transform.position, volume);
                }
            }
        }
    }
}
