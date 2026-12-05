using UnityEngine;
using TMPro;

public class LockedDoor : MonoBehaviour
{
    [Header("Required Items")]
    public bool requireFireExtinguisher = true;
    public bool requireFireAlarm = true;

    [Header("Door Swing Settings")]
    public float openAngle = 90f;
    public float smoothSpeed = 5f;

    [Header("Audio")]
    public AudioClip lockedSound;
    public AudioClip openSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    [Header("World Space UI Prompt")]
    public GameObject promptUI;        // Drag this door's World Space Canvas here
    public TextMeshProUGUI promptText; // Drag the TMP Text here
    public string openPrompt = "Open: F";

    private AudioSource audioSource;
    private bool isOpen = false;
    private PlayerInventory nearbyPlayer;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        closedRotation = transform.localRotation;
        openRotation = Quaternion.Euler(transform.localEulerAngles + new Vector3(0, openAngle, 0));

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        if (promptText != null && !string.IsNullOrEmpty(openPrompt))
        {
            promptText.text = openPrompt;
        }
    }

    private void Update()
    {
        if (isOpen)
        {
            transform.localRotation = Quaternion.Slerp(transform.localRotation, openRotation, Time.deltaTime * smoothSpeed);
            return;
        }

        if (nearbyPlayer != null && Input.GetKeyDown(KeyCode.F))
        {
            if (HasRequiredItems(nearbyPlayer))
            {
                isOpen = true;
                PlayClip(openSound);
                if (promptUI != null) promptUI.SetActive(false);
            }
            else
            {
                PlayClip(lockedSound);
            }
        }
    }

    private bool HasRequiredItems(PlayerInventory player)
    {
        if (requireFireExtinguisher && !player.hasFireExtinguisher) return false;
        if (requireFireAlarm && !player.hasFireAlarm) return false;
        return true;
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null) return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip, soundVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(clip, transform.position, soundVolume);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isOpen) return;

        PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
        if (player != null)
        {
            nearbyPlayer = player;
            if (promptUI != null) promptUI.SetActive(true);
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

