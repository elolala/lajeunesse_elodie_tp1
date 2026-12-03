using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CrabHealth : MonoBehaviour
{
    [Header("Vie")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("UI")]
    [SerializeField] private GameObject healthBarRoot;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image backgroundImage;

    [Header("Couleurs")]
    [SerializeField] private Color fullColor = Color.red;
    [SerializeField] private Color lowColor = new Color(0.6f, 0f, 0f);

    [Header("Flash degats")]
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    [Header("Boss fight")]
    [SerializeField] private CrabBossFight bossFight;

    [Header("Cutscene de mort")]
    [SerializeField] private PlayableDirector deathCutscene;
    [SerializeField] private GameObject[] hideOnDeath;
    [SerializeField] private GameObject[] showOnDeath;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private Animator crabAnimator;
    [SerializeField] private string deathTriggerName = "Death";

    [Header("Son de la cutscene de mort")]
    [SerializeField] private AudioClip deathCutsceneSound;
    [SerializeField] private AudioSource deathSoundSource;
    [SerializeField] private float deathSoundVolume = 1f;

    [Header("Mort - secours")]
    [SerializeField] private bool loadSceneOnDeath = false;
    [SerializeField] private string winSceneName = "Reussite";

    private bool dead = false;
    private MaterialPropertyBlock block;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();

        if (deathSoundSource != null)
        {
            deathSoundSource.playOnAwake = false;
            deathSoundSource.loop = false;
            deathSoundSource.spatialBlend = 0f;
        }
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;

        if (bossFight != null && bossFight.IsInvincible)
        {
            Debug.Log("[Boss] Le crabe est protege par la bulle, degats ignores.");
            return;
        }

        currentHealth -= amount;

        Debug.Log("[Boss] Degats : " + amount + " | vie restante = " + currentHealth);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }

        UpdateBar();
        StartCoroutine(FlashRoutine());
    }

    public void Heal(float amount)
    {
        if (dead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateBar();
    }

    private void Die()
    {
        if (dead) return;

        dead = true;

        Debug.Log("[Boss] Crabe mort.");

        // 1. On arrete le combat AVANT tout le reste
        if (bossFight != null)
            bossFight.OnBossDied();

        // 2. Son de la cutscene : AudioSource dedie, independant du crabe
        if (deathCutsceneSound != null)
        {
            if (deathSoundSource != null)
            {
                deathSoundSource.PlayOneShot(deathCutsceneSound, deathSoundVolume);
                Debug.Log("[Boss] Son cutscene joue (AudioSource) : " + deathCutsceneSound.name);
            }
            else
            {
                AudioSource.PlayClipAtPoint(deathCutsceneSound, transform.position, deathSoundVolume);
                Debug.Log("[Boss] Son cutscene joue (fallback) : " + deathCutsceneSound.name);
            }
        }

        // 3. L'animator peut jouer la mort
        if (crabAnimator != null && !string.IsNullOrEmpty(deathTriggerName))
            crabAnimator.SetTrigger(deathTriggerName);

        if (deathEffect != null)
            deathEffect.SetActive(true);

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);

        // 4. On eteint les originaux
        if (hideOnDeath != null)
        {
            foreach (GameObject go in hideOnDeath)
            {
                if (go != null)
                {
                    go.SetActive(false);
                    Debug.Log("[Boss] Cache : " + go.name);
                }
            }
        }

        // 5. On allume les doublures
        if (showOnDeath != null)
        {
            foreach (GameObject go in showOnDeath)
            {
                if (go != null)
                {
                    go.SetActive(true);
                    Debug.Log("[Boss] Affiche : " + go.name);
                }
            }
        }

        // 6. On lance la cutscene
        if (deathCutscene != null)
        {
            deathCutscene.gameObject.SetActive(true);
            deathCutscene.Play();

            Debug.Log("[Boss] Cutscene de mort lancee.");
            return;
        }

        if (loadSceneOnDeath)
            SceneManager.LoadScene(winSceneName);
    }

    private void UpdateBar()
    {
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (fillImage == null) return;

        RectTransform rt = fillImage.rectTransform;

        rt.pivot = new Vector2(0f, 0.5f);
        rt.localScale = new Vector3(ratio, 1f, 1f);

        fillImage.color = Color.Lerp(lowColor, fullColor, ratio);
    }

    private System.Collections.IEnumerator FlashRoutine()
    {
        if (renderers == null || renderers.Length == 0)
            yield break;

        if (block == null)
            block = new MaterialPropertyBlock();

        foreach (var r in renderers)
        {
            if (r == null) continue;

            r.GetPropertyBlock(block);
            block.SetColor("_BaseColor", flashColor);
            block.SetColor("_Color", flashColor);
            r.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (var r in renderers)
        {
            if (r == null) continue;
            r.SetPropertyBlock(null);
        }
    }
}
