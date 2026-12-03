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

    [Header("Highlight")]
    [SerializeField] private CannonHighlight highlight;

    [Header("Debug")]
    [SerializeField] private bool showLogs = false;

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

        if (highlight != null)
            highlight.SetHighlight(false);
    }

    // Ce canon a-t-il le droit de tirer (alternance) ?
    public bool IsAllowed()
    {
        return CannonManager.Instance == null || CannonManager.Instance.CanFire(this);
    }

    void Update()
    {
        if (promptUI == null) return;

        // 1. Le joueur est-il assez proche ?
        if (player != null)
        {
            float d = Vector3.Distance(transform.position, player.position);
            playerInRange = d <= interactDistance;
        }

        // 2. Est-ce le tour du joueur ?
        bool playerTurn = bossFight == null || !bossFight.IsInvincible;

        // 3. Ce n'est pas le meme canon qu'au tir precedent ?
        bool allowed = IsAllowed();

        // 4. Visible seulement si les trois conditions sont reunies
        bool visible = playerInRange && playerTurn && allowed;

        if (visible != wasVisible)
        {
            promptUI.SetActive(visible);
            wasVisible = visible;

            // Highlight vert sur le canon utilisable
            if (highlight != null)
                highlight.SetHighlight(visible);

            if (showLogs)
                Debug.Log("[CannonPrompt] Prompt " + (visible ? "affiche" : "cache")
                          + " | proche=" + playerInRange
                          + " | tour du joueur=" + playerTurn
                          + " | autorise=" + allowed);
        }

        // 5. Tir avec E, seulement quand le prompt est visible
        if (visible && Keyboard.current != null
            && Keyboard.current[shootKey].wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (!canShoot) return;

        canShoot = false;

        // 1. Son du canon
        if (audioSource != null && cannonSound != null)
            audioSource.PlayOneShot(cannonSound);

        // 2. Degats au crabe
        CrabHealth health = bossFight != null ? bossFight.GetComponent<CrabHealth>() : null;

        if (health != null)
            health.TakeDamage(damage);

        // 3. On enregistre ce canon comme le dernier utilise
        if (CannonManager.Instance != null)
            CannonManager.Instance.RegisterShot(this);

        // 4. Le crabe reprend son attaque : bulle + bombes
        if (bossFight != null)
            bossFight.OnPlayerShot();

        // 5. On eteint le highlight tout de suite
        if (highlight != null)
            highlight.SetHighlight(false);

        Debug.Log("[CannonPrompt] Tir de " + name + " | degats = " + damage);

        Invoke(nameof(ResetShoot), shootCooldown);
    }

    private void ResetShoot()
    {
        canShoot = true;
    }
}
