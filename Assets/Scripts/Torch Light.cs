using UnityEngine;

public class FlashlightToggle : MonoBehaviour
{
    public Light flashLight;
    public AudioSource audioSource;
    public AudioClip soundFlashlightOn;
    public AudioClip soundFlashlightOff;

    private bool isActive = false;

    void Start()
    {
        // Ensure the flashlight starts in the off position
        isActive = false;
        if (flashLight != null)
        {
            flashLight.enabled = false;
        }
    }

    void Update()
    {
        // Toggle with the R key
        if (Input.GetKeyDown(KeyCode.R))
        {
            isActive = !isActive;
            flashLight.enabled = isActive;

            if (isActive && soundFlashlightOn != null)
            {
                audioSource.PlayOneShot(soundFlashlightOn);
            }
            else if (!isActive && soundFlashlightOff != null)
            {
                audioSource.PlayOneShot(soundFlashlightOff);
            }
        }
    }
}
