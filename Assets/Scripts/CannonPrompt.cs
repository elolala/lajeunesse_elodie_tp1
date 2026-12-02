using UnityEngine;
using UnityEngine.InputSystem;

public class CannonPrompt : MonoBehaviour
{
    [Header("Prompt")]
    [SerializeField] private GameObject promptUI;        // CannonPromptCanvas

    [Header("Boss")]
    [SerializeField] private CrabBossFight bossFight;    // le crabe

    [Header("Joueur")]
    [SerializeField] private Transform player;           // PlayerArmature
    [SerializeField] private float interactDistance = 5f;

    [Header("Tir")]
    [SerializeField] private Key shootKey = Key.E;
    [SerializeField] private float damage = 20f;
    [SerializeField] private AudioClip cannonSound;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float shootCooldown = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool showLogs = true;

    private bool playerInRange = false;
    private bool wasVisible = false;
    private bool canShoot = true;

    void Start()
    {
        if (player == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) player = go.transform;
        }

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (promptUI != null)
            promptUI.SetActive(false);

        Debug.Log("[CannonPrompt][Start] promptUI=" + (promptUI != null ? promptUI.name : "NULL")
                  + " | bossFight=" + (bossFight != null ? "OK" : "NULL")
                  + " | player=" + (player != null ? player.name : "NULL")
                  + " | audioSource=" + (audioSource != null ? "OK" : "NULL")
                  + " | cannonSound=" + (cannonSound != null ? cannonSound.name : "NULL"));
    }

    void Update()
    {
        if (promptUI == null)
        {
            Debug.LogWarning("[CannonPrompt] promptUI est NULL : rien a afficher.");
            return;
        }

        // 1. Le joueur est-il assez proche ?
        if (player != null)
        {
            float d = Vector3.Distance(transform.position, player.position);
            playerInRange = d <= interactDistance;
        }

        // 2. Est-ce le tour du joueur ?
        bool playerTurn = bossFight == null || !bossFight.IsInvincible;

        // 3. Visible seulement si proche ET que le crabe n'attaque pas
        bool visible = playerInRange && playerTurn;

        if (visible != wasVisible)
        {
            promptUI.SetActive(visible);
            wasVisible = visible;

            if (showLogs)
                Debug.Log("[CannonPrompt] Prompt " + (visible ? "affiche" : "cache")
                          + " | proche=" + playerInRange
                          + " | tour du joueur=" + playerTurn);
        }

        // 4. Tir avec E, seulement quand le prompt est visible
        if (visible && Keyboard.current != null
            && Keyboard.current[shootKey].wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (!canShoot)
        {
            Debug.Log("[CannonPrompt] Tir ignore : cooldown en cours.");
            return;
        }

        canShoot = false;

        // 1. Son du canon
        if (audioSource != null && cannonSound != null)
        {
            audioSource.PlayOneShot(cannonSound);
            Debug.Log("[CannonPrompt] Son canon joue : " + cannonSound.name);
        }
        else
        {
            Debug.LogWarning("[CannonPrompt] Pas de son : audioSource=" + (audioSource != null)
                             + " | cannonSound=" + (cannonSound != null));
        }

        // 2. Degats au crabe
        CrabHealth health = bossFight != null ? bossFight.GetComponent<CrabHealth>() : null;

        if (health != null)
        {
            health.TakeDamage(damage);
            Debug.Log("[CannonPrompt] Degats envoyes : " + damage);
        }
        else
        {
            Debug.LogWarning("[CannonPrompt] CrabHealth introuvable sur le crabe.");
        }

        // 3. Le crabe reprend son attaque : bulle + bombes
        if (bossFight != null)
            bossFight.OnPlayerShot();

        // 4. Delai pour eviter le spam
        Invoke(nameof(ResetShoot), shootCooldown);
    }

    private void ResetShoot()
    {
        canShoot = true;
    }
}
