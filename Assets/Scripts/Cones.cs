using UnityEngine;

public class HazardCone : MonoBehaviour
{
    public Transform startPoint;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        ResetPlayer(other.gameObject);
    }

    private void OnCollisionEnter(Collision other)
    {
        ResetPlayer(other.gameObject);
    }

    private void ResetPlayer(GameObject hitObject)
    {
        PlayerInventory player = hitObject.GetComponentInParent<PlayerInventory>();
        if (player != null && startPoint != null)
        {
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.PlayOneShot(audioSource.clip);
            }

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }

            player.transform.position = startPoint.position;
            player.transform.rotation = startPoint.rotation;

            if (cc != null)
            {
                cc.enabled = true;
            }

            Debug.Log("Touched a cone! Returning to start.");
        }
    }
}
