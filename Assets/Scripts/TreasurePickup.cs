using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class TreasurePickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Key pickupKey = Key.E;
    [SerializeField] private GameObject promptUI;
    [SerializeField] private AudioClip pickupSound;

    [Header("Animation")]
    [SerializeField] private Animator treasureAnimator;
    [SerializeField] private string pickupTriggerName = "Pickup";

    [Header("Cutscene")]
    [SerializeField] private PlayableDirector cutscene3;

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

        if (PearlCounter.Instance != null)
            PearlCounter.Instance.AddPearl();

        if (treasureAnimator != null && !string.IsNullOrEmpty(pickupTriggerName))
            treasureAnimator.SetTrigger(pickupTriggerName);

        if (audioSource != null && pickupSound != null)
            audioSource.PlayOneShot(pickupSound);

        if (promptUI != null)
            promptUI.SetActive(false);

        if (cutscene3 != null)
            cutscene3.Play();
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
