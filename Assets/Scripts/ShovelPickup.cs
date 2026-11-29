using UnityEngine;
using UnityEngine.InputSystem;

public class ShovelPickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Key pickupKey = Key.E;
    [SerializeField] private GameObject promptUI;
    [SerializeField] private AudioClip pickupSound;

    [Header("Animation")]
    [SerializeField] private Animator shovelAnimator;
    [SerializeField] private string pickupTriggerName = "Pickup";

    private bool playerInRange = false;
    private bool pickedUp = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (promptUI != null)
            promptUI.SetActive(false);
    }

    void Update()
    {
        if (pickedUp || !playerInRange)
            return;

        if (Keyboard.current[pickupKey].wasPressedThisFrame)
        {
            PickUp();
        }
    }

    private void PickUp()
    {
        pickedUp = true;

        if (DigManager.Instance != null)
            DigManager.Instance.HasShovel = true;

        if (LevelTimer.Instance != null)
            LevelTimer.Instance.StartTimer();

        if (shovelAnimator != null && !string.IsNullOrEmpty(pickupTriggerName))
            shovelAnimator.SetTrigger(pickupTriggerName);

        if (audioSource != null && pickupSound != null)
            audioSource.PlayOneShot(pickupSound);

        if (promptUI != null)
            promptUI.SetActive(false);

        // Deplace la pelle hors de la zone d'interaction
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (pickedUp)
            return;

        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (promptUI != null)
            promptUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (promptUI != null)
            promptUI.SetActive(false);
    }
}
