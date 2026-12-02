using System.Collections;
using UnityEngine;

public class CrabBossFight : MonoBehaviour
{
    [Header("Phases")]
    [SerializeField] private float attackPhaseDuration = 20f;
    [SerializeField] private float vulnerablePhaseDuration = 10f;
    [SerializeField] private bool startWithAttackPhase = true;

    [Header("Bulle d'invincibilite")]
    [SerializeField] private GameObject shieldBubble;
    [SerializeField] private AudioClip bubbleOnSound;
    [SerializeField] private AudioClip bubbleOffSound;
    [SerializeField] private float bubbleSoundVolume = 1f;

    [Header("Attaques du crabe")]
    [SerializeField] private BombAttack bombAttack;

    [Header("Arene")]
    [SerializeField] private BossArena arena;

    [Header("Vie")]
    [SerializeField] private CrabHealth crabHealth;

    private bool invincible = false;
    private bool running = false;
    private bool dead = false;

    private AudioSource audioSource;

    public bool IsInvincible { get { return invincible; } }

    void Start()
    {
        if (crabHealth == null)
            crabHealth = GetComponent<CrabHealth>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        if (shieldBubble != null)
            shieldBubble.SetActive(false);

        if (bombAttack != null)
            bombAttack.StopAttack();
    }

    public void StartFight()
    {
        if (running || dead) return;

        running = true;

        if (arena != null)
            arena.Activate();

        Debug.Log("[Boss] Combat lance.");
        StartCoroutine(FightLoop(startWithAttackPhase));
    }

    // Appele quand le joueur tire au canon : la phase vulnerable s'arrete tout de suite
    public void OnPlayerShot()
    {
        if (!running || dead) return;
        if (invincible) return;

        Debug.Log("[Boss] Tir du joueur : fin de la phase vulnerable, retour en ATTAQUE.");

        StopAllCoroutines();
        StartCoroutine(FightLoop(true));
    }

    private IEnumerator FightLoop(bool startWithAttack)
    {
        bool attacking = startWithAttack;

        while (running && !dead)
        {
            SetPhase(attacking);

            yield return new WaitForSeconds(attacking ? attackPhaseDuration : vulnerablePhaseDuration);

            if (dead) yield break;

            attacking = !attacking;
        }
    }

    private void SetPhase(bool attacking)
    {
        invincible = attacking;

        if (shieldBubble != null)
            shieldBubble.SetActive(attacking);

        AudioClip clip = attacking ? bubbleOnSound : bubbleOffSound;

        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip, bubbleSoundVolume);

        if (bombAttack != null)
        {
            if (attacking) bombAttack.StartAttack();
            else bombAttack.StopAttack();
        }

        Debug.Log(attacking
            ? "[Boss] Phase ATTAQUE (" + attackPhaseDuration + "s)."
            : "[Boss] Phase VULNERABLE (" + vulnerablePhaseDuration + "s).");
    }

    public void OnBossDied()
    {
        if (dead) return;

        dead = true;
        running = false;
        invincible = false;

        if (shieldBubble != null)
            shieldBubble.SetActive(false);

        if (audioSource != null && bubbleOffSound != null)
            audioSource.PlayOneShot(bubbleOffSound, bubbleSoundVolume);

        if (bombAttack != null)
            bombAttack.StopAttack();

        if (arena != null)
            arena.Deactivate();

        Debug.Log("[Boss] Crabe mort, combat termine.");
    }
}
