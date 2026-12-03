using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

[RequireComponent(typeof(Collider))]
public class CrabQuestGiver : MonoBehaviour
{
    // Drapeau partage : vrai une fois la quete vue.
    // Les autres scripts (la pelle) le lisent pour savoir s'ils sont debloques.
    public static bool QuestSeen { get; private set; } = false;

    [Header("Prompt")]
    [SerializeField] private GameObject promptUI;

    [Header("Dialogue (secours)")]
    [SerializeField] private GameObject dialogueCanvas;
    [SerializeField] private TMPro.TMP_Text dialogueText;

    [Header("Cutscenes")]
    [SerializeField] private PlayableDirector questCutscene;
    [SerializeField] private bool playQuestCutscene = true;
    [SerializeField] private PlayableDirector rewardCutscene;
    [SerializeField] private bool playRewardCutscene = true;

    [Header("Lignes - premiere rencontre")]
    [TextArea(2, 4)]
    [SerializeField]
    private string[] questLines = new string[]
    {
        "Ohé ! Toi là-bas !",
        "J'ai perdu mon coquillage préféré quelque part sur cette plage...",
        "Prends cette pelle et creuse les tas de sable, tu le trouveras !",
        "Rapporte-le-moi et je te donnerai ta première perle."
    };

    [Header("Lignes - retour du coquillage")]
    [TextArea(2, 4)]
    [SerializeField]
    private string[] rewardLines = new string[]
    {
        "Tu l'as trouvé ! Mon coquillage !",
        "Bravo, tu es un vrai chercheur de trésors !",
        "Voici ta première perle, tu l'as bien méritée.",
        "Il t'en reste deux à trouver. Bonne chance !"
    };

    [Header("Recompense")]
    [SerializeField] private int pearlsGiven = 1;

    [Header("Evenements")]
    [SerializeField] private UnityEvent onQuestStart;
    [SerializeField] private UnityEvent onRewardStart;
    [SerializeField] private UnityEvent onDialogueEnd;

    private readonly System.Collections.Generic.HashSet<Collider>
        playerColliders = new System.Collections.Generic.HashSet<Collider>();

    private bool questGiven;
    private bool rewardGiven;
    private bool talking;
    private string[] activeLines;
    private int lineIndex;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        if (promptUI != null) promptUI.SetActive(false);
        if (dialogueCanvas != null) dialogueCanvas.SetActive(false);

        Debug.Log("[CrabQuestGiver][Start] promptUI=" + (promptUI != null ? promptUI.name : "NULL")
                  + " | questCutscene=" + (questCutscene != null ? questCutscene.name : "NULL")
                  + " | rewardCutscene=" + (rewardCutscene != null ? rewardCutscene.name : "NULL")
                  + " | QuestSeen=" + QuestSeen);
    }

    // A appeler si tu recommences une partie
    public static void ResetQuest()
    {
        QuestSeen = false;
    }

    private bool IsPlayer(Collider other)
    {
        Transform current = other.transform;
        while (current != null)
        {
            if (current.CompareTag("Player")) return true;
            current = current.parent;
        }
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        playerColliders.Add(other);

        Debug.Log("[CrabQuestGiver] Joueur dans la zone : " + other.name
                  + " | ShellPickup.HasShell=" + ShellPickup.HasShell
                  + " | QuestSeen=" + QuestSeen);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!playerColliders.Remove(other)) return;

        if (playerColliders.Count == 0 && !talking)
        {
            if (promptUI != null) promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (talking)
        {
            bool next = (Mouse.current != null &&
                         Mouse.current.leftButton.wasPressedThisFrame)
                     || (Keyboard.current != null &&
                         Keyboard.current.eKey.wasPressedThisFrame);

            if (next) NextLine();
            return;
        }

        if (playerColliders.Count == 0) return;

        bool canReward = ShellPickup.HasShell && !rewardGiven;
        bool canQuest = !questGiven;
        bool interactable = canReward || canQuest;

        if (promptUI != null && promptUI.activeSelf != interactable)
        {
            promptUI.SetActive(interactable);

            Debug.Log("[CrabQuestGiver] Prompt " + (interactable ? "affiche" : "cache")
                      + " | canQuest=" + canQuest
                      + " | canReward=" + canReward);
        }

        if (!interactable) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (canReward)
            {
                // ---- RETOUR DU COQUILLAGE ----
                if (playRewardCutscene && rewardCutscene != null)
                {
                    rewardGiven = true;
                    ShellPickup.HasShell = false;

                    if (promptUI != null) promptUI.SetActive(false);

                    LockMovement(true);
                    rewardCutscene.gameObject.SetActive(true);
                    rewardCutscene.Play();

                    Debug.Log("[CrabQuestGiver] Cutscene de RECOMPENSE lancee.");
                    return;
                }

                StartReward();
            }
            else
            {
                // ---- PREMIERE RENCONTRE ----
                // On deverrouille la pelle AVANT de lancer la cinématique,
                // pour que le joueur puisse la prendre des la fin.
                QuestSeen = true;
                questGiven = true;

                if (playQuestCutscene && questCutscene != null)
                {
                    if (promptUI != null) promptUI.SetActive(false);

                    LockMovement(true);
                    questCutscene.gameObject.SetActive(true);
                    questCutscene.Play();

                    Debug.Log("[CrabQuestGiver] Cutscene de QUETE lancee. Pelle debloquee.");
                    return;
                }

                StartQuest();
            }
        }
    }

    private void StartQuest()
    {
        talking = true;
        lineIndex = 0;
        activeLines = questLines;
        OpenDialogue();
        onQuestStart.Invoke();
        LockMovement(true);
    }

    private void StartReward()
    {
        talking = true;
        lineIndex = 0;
        activeLines = rewardLines;
        OpenDialogue();
        onRewardStart.Invoke();
        LockMovement(true);
    }

    private void OpenDialogue()
    {
        if (promptUI != null) promptUI.SetActive(false);
        if (dialogueCanvas != null) dialogueCanvas.SetActive(true);
        ShowLine();
    }

    private void ShowLine()
    {
        if (dialogueText != null && activeLines != null &&
            lineIndex < activeLines.Length)
        {
            dialogueText.text = activeLines[lineIndex];
        }
    }

    private void NextLine()
    {
        lineIndex++;

        if (activeLines == null || lineIndex >= activeLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowLine();
    }

    private void EndDialogue()
    {
        talking = false;

        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(false);

        bool wasReward = ShellPickup.HasShell && !rewardGiven;

        if (wasReward)
        {
            rewardGiven = true;
            ShellPickup.HasShell = false;

            if (PearlCounter.Instance != null)
                PearlCounter.Instance.AddPearl(pearlsGiven);

            Debug.Log("Perle obtenue !");
        }
        else
        {
            questGiven = true;
            QuestSeen = true;   // au cas ou on passe par le dialogue de secours
            Debug.Log("[CrabQuestGiver] Quete vue (dialogue). Pelle debloquee.");
        }

        LockMovement(false);
        onDialogueEnd.Invoke();

        if (playerColliders.Count > 0 && promptUI != null)
            promptUI.SetActive(true);
    }

    private void LockMovement(bool locked)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[CrabQuestGiver] Aucun objet tague Player.");
            return;
        }

        foreach (var mb in player.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            if (mb.GetType().Name.Contains("ThirdPersonController"))
                mb.enabled = !locked;
        }
    }
}
