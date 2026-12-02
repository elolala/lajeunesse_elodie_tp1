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

    [Header("Attaques du crabe")]
    [SerializeField] private MonoBehaviour attackScript;

    [Header("Vie")]
    [SerializeField] private CrabHealth crabHealth;

    private bool invincible = false;
    private bool running = false;
    private bool dead = false;

    public bool IsInvincible { get { return invincible; } }

    void Start()
    {
        if (crabHealth == null)
            crabHealth = GetComponent<CrabHealth>();

        if (shieldBubble != null)
            shieldBubble.SetActive(false);

        if (attackScript != null)
            attackScript.enabled = false;
    }

    public void StartFight()
    {
        if (running || dead) return;

        running = true;
        Debug.Log("[Boss] Combat lance.");

        if (startWithAttackPhase)
            StartCoroutine(FightLoop(true));
        else
            StartCoroutine(FightLoop(false));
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

        if (attackScript != null)
            attackScript.enabled = attacking;

        Debug.Log(attacking
            ? "[Boss] Phase ATTAQUE - le crabe est invincible."
            : "[Boss] Phase VULNERABLE - le crabe peut etre frappe.");
    }

    public void OnBossDied()
    {
        if (dead) return;

        dead = true;
        running = false;
        invincible = false;

        if (shieldBubble != null)
            shieldBubble.SetActive(false);

        if (attackScript != null)
            attackScript.enabled = false;

        Debug.Log("[Boss] Crabe mort.");
    }
}
