using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class CrabPearlGift : MonoBehaviour
{
    [Header("Cutscene")]
    [SerializeField] private PlayableDirector pearlCutscene;

    [Header("Interaction")]
    [SerializeField] private Key interactKey = Key.E;
    [SerializeField] private float interactDistance = 6f;
    [SerializeField] private GameObject promptUI;

    [Header("Condition")]
    [SerializeField] private bool requireShell = true;
    [SerializeField] private bool onlyOnce = true;

    [Header("Debug")]
    [SerializeField] private bool showLogs = true;

    private Transform player;
    private DigManager dig;
    private bool playerInRange = false;
    private bool done = false;
    private bool wasVisible = false;

    void Start()
    {
        var go = GameObject.FindGameObjectWithTag("Player");
        if (go != null) player = go.transform;

        dig = FindObjectOfType<DigManager>();

        if (promptUI != null)
            promptUI.SetActive(false);

        Debug.Log("[CrabPearl] Start | player=" + (player != null ? player.name : "NULL")
                  + " | dig=" + (dig != null ? "trouve" : "NULL")
                  + " | pearlCutscene=" + (pearlCutscene != null ? pearlCutscene.name : "NULL")
                  + " | promptUI=" + (promptUI != null ? promptUI.name : "NULL"));
    }

    void Update()
    {
        if (done || player == null) return;

        // 1. Le coquillage a-t-il ete ramasse ?
        bool hasShell = !requireShell;

        if (requireShell)
        {
            if (dig == null)
            {
                hasShell = false;
            }
            else
            {
                hasShell = dig.HasShovel;
            }
        }

        // 2. Distance au joueur
        float d = Vector3.Distance(transform.position, player.position);
        playerInRange = d <= interactDistance;

        // 3. Prompt visible seulement si proche ET coquillage ramasse
        bool visible = playerInRange && hasShell;

        if (promptUI != null && visible != wasVisible)
        {
            promptUI.SetActive(visible);
            wasVisible = visible;

            if (showLogs)
                Debug.Log("[CrabPearl] Prompt " + (visible ? "affiche" : "cache")
                          + " | proche=" + playerInRange
                          + " | coquillage=" + hasShell
                          + " | distance=" + d.ToString("F1"));
        }

        // 4. Appui sur E
        if (visible && Keyboard.current != null
            && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            if (showLogs)
                Debug.Log("[CrabPearl] Touche E pressee : lancement de la cutscene.");

            GivePearl();
        }
    }

    private void GivePearl()
    {
        if (done) return;

        done = true;

        if (promptUI != null)
            promptUI.SetActive(false);

        if (pearlCutscene == null)
        {
            Debug.LogWarning("[CrabPearl] pearlCutscene est NULL : rien a lancer.");
            return;
        }

        pearlCutscene.gameObject.SetActive(true);
        pearlCutscene.Play();

        Debug.Log("[CrabPearl] Cutscene de la perle lancee : " + pearlCutscene.name);
    }
}
