using UnityEngine;
using UnityEngine.InputSystem;

public class ShovelPickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Key pickupKey = Key.E;
    [SerializeField] private GameObject promptUI;
    [SerializeField] private AudioClip pickupSound;

    [Header("Blocage")]
    [SerializeField] private GameObject hintUI;        // texte "Parle d'abord au crabe"

    [Header("Animation")]
    [SerializeField] private Animator shovelAnimator;
    [SerializeField] private string pickupTriggerName = "Pickup";

    [Header("Timeline")]
    [SerializeField] private UnityEngine.Playables.PlayableDirector cutsceneAfterPickup;

    private bool playerInRange = false;
    private bool pickedUp = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (promptUI != null)
            promptUI.SetActive(false);

        if (hintUI != null)
            hintUI.SetActive(false);
    }

    void Update()
    {
        // ---- La pelle est bloquee tant que la quete n'a pas ete vue ----
        if (!CrabQuestGiver.QuestSeen)
        {
            if (promptUI != null && promptUI.activeSelf)
                promptUI.SetActive(false);

            // Indice visuel pour que le joueur comprenne pourquoi
            if (hintUI != null && playerInRange && !hintUI.activeSelf)
                hintUI.SetActive(true);

            return;
        }

        // Une fois la quete vue, on eteint l'indice
        if (hintUI != null && hintUI.activeSelf)
            hintUI.SetActive(false);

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

        if (hintUI != null)
            hintUI.SetActive(false);

        // Timeline optionnelle apres le ramassage
        if (cutsceneAfterPickup != null)
        {
            cutsceneAfterPickup.gameObject.SetActive(true);
            cutsceneAfterPickup.Play();
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (pickedUp)
            return;

        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (CrabQuestGiver.QuestSeen && promptUI != null)
            promptUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (promptUI != null)
            promptUI.SetActive(false);

        if (hintUI != null)
            hintUI.SetActive(false);
    }
}
