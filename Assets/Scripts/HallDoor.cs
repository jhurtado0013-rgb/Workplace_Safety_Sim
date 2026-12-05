using UnityEngine;
using TMPro;

public class Door : MonoBehaviour
{
    [Header("Door Swing Settings")]
    public float openAngle = 90f;
    public float smoothSpeed = 5f;

    [Header("Door Audio")]
    public AudioClip openSound;
    public AudioClip closeSound;

    [Header("World Space UI Prompt")]
    public GameObject promptUI;           // Drag "Door Prompts" (parent) here
    public TextMeshProUGUI frontText;     // Drag "Door Text -> hall door" here
    public TextMeshProUGUI backText;      // Drag "Back Text -> hall door" here

    [Header("Prompt Strings")]
    public string frontOpenPrompt = "Push: F";
    public string backOpenPrompt = "Pull: F";
    public string closePrompt = "Close: F";

    private AudioSource audioSource;
    private bool isOpen = false;
    private bool playerNearby = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        closedRotation = transform.localRotation;
        openRotation = Quaternion.Euler(transform.localEulerAngles + new Vector3(0, openAngle, 0));

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * smoothSpeed);

        if (playerNearby && Input.GetKeyDown(KeyCode.F))
        {
            ToggleDoor();
        }
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        PlayDoorSound();
        UpdatePromptText();
    }

    private void UpdatePromptText()
    {
        if (frontText != null)
        {
            frontText.text = isOpen ? closePrompt : frontOpenPrompt;
        }

        if (backText != null)
        {
            backText.text = isOpen ? closePrompt : backOpenPrompt;
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.GetComponentInParent<PlayerInventory>() != null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
        {
            playerNearby = true;
            UpdatePromptText();
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
        {
            playerNearby = false;
            if (promptUI != null) promptUI.SetActive(false);
        }
    }

    private void PlayDoorSound()
    {
        if (audioSource == null) return;

        if (isOpen && openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }
        else if (!isOpen)
        {
            AudioClip clipToPlay = closeSound != null ? closeSound : openSound;
            if (clipToPlay != null)
            {
                audioSource.PlayOneShot(clipToPlay);
            }
        }
    }
}

