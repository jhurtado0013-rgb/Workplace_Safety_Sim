using UnityEngine;

public class RemoteAudioTrigger : MonoBehaviour
{
    public AudioSource phoneAudioSource; // Drag your Phone object here in the Inspector
    public bool ringOnlyOnce = false;    // Check this if it shouldn't re-trigger after the first time
    private bool hasRung = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ringOnlyOnce && hasRung) return;

            if (phoneAudioSource != null && !phoneAudioSource.isPlaying)
            {
                phoneAudioSource.Play();
                hasRung = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && phoneAudioSource != null)
        {
            phoneAudioSource.Stop();
        }
    }
}
