using System.Collections;
using UnityEngine;
using TMPro;

namespace StealthGame
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class ControlsHintFade : MonoBehaviour
    {
        [Header("Timing")]
        public float displayDuration = 6f;
        public float fadeDuration = 1.5f;

        private TextMeshProUGUI hintText;

        private void Start()
        {
            hintText = GetComponent<TextMeshProUGUI>();
            StartCoroutine(FadeOutRoutine());
        }

        private IEnumerator FadeOutRoutine()
        {
            // Wait while the player reads the controls
            yield return new WaitForSeconds(displayDuration);

            float elapsed = 0f;
            Color startColor = hintText.color;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                hintText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }

            // Disable the text object once completely invisible
            gameObject.SetActive(false);
        }
    }
}
