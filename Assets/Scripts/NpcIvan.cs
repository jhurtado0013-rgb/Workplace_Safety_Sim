using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("World Space Prompt (On NPC)")]
    public GameObject talkPromptUI;      // Drag the NPC's World Space "Talk: F" Canvas here
    public TextMeshProUGUI promptText;   // Optional: drag the prompt TMP Text here
    public string promptMessage = "Talk: F";

    [Header("Screen Space Dialogue Box (On HUD Canvas)")]
    public GameObject dialoguePanel;     // Drag your bottom-screen dialogue panel/box here
    public TextMeshProUGUI dialogueText; // Drag the TMP Text inside the dialogue panel here
    [TextArea(2, 4)]
    public string dialogueLine = "The door seems to be locked. I think finding the Fire Extinguisher and Fire Alarm will unlock it.";

    [Header("Audio")]
    public AudioClip talkSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    private AudioSource audioSource;
    private bool playerNearby = false;
    private bool isTalking = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (talkPromptUI != null)
        {
            talkPromptUI.SetActive(false);
        }

        if (promptText != null && !string.IsNullOrEmpty(promptMessage))
        {
            promptText.text = promptMessage;
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerNearby) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isTalking)
            {
                StartDialogue();
            }
            else
            {
                EndDialogue();
            }
        }
    }

    private void StartDialogue()
    {
        isTalking = true;

        if (talkPromptUI != null) talkPromptUI.SetActive(false);

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (dialogueText != null) dialogueText.text = dialogueLine;

        PlayTalkSound();
    }

    private void EndDialogue()
    {
        isTalking = false;

        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (playerNearby && talkPromptUI != null)
        {
            talkPromptUI.SetActive(true);
        }
    }

    private void PlayTalkSound()
    {
        if (talkSound == null) return;

        if (audioSource != null)
        {
            audioSource.PlayOneShot(talkSound, soundVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(talkSound, transform.position, soundVolume);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
        if (player != null)
        {
            playerNearby = true;
            if (!isTalking && talkPromptUI != null)
            {
                talkPromptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
        if (player != null)
        {
            playerNearby = false;
            if (talkPromptUI != null) talkPromptUI.SetActive(false);
            EndDialogue();
        }
    }
}

