using System.Collections;
using UnityEngine;

public class AudioZoneTrigger : MonoBehaviour
{
    public float fadeDuration = 1.5f; // How many seconds it takes to fade in/out
    private AudioSource audioSource;
    private float targetVolume;
    private Coroutine fadeCoroutine;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        // Remembers whatever volume you set in the Inspector (e.g., 1.0)
        targetVolume = audioSource.volume;
        audioSource.volume = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeAudio(targetVolume, false));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeAudio(0f, true));
        }
    }

    private IEnumerator FadeAudio(float endVolume, bool stopWhenDone)
    {
        if (!audioSource.isPlaying && endVolume > 0f)
        {
            audioSource.Play();
        }

        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, endVolume, timer / fadeDuration);
            yield return null;
        }

        audioSource.volume = endVolume;

        if (stopWhenDone)
        {
            audioSource.Stop();
        }
    }
}
