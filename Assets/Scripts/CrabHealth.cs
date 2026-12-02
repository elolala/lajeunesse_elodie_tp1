using UnityEngine;
using UnityEngine.UI;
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

    [Header("Mort")]
    [SerializeField] private bool loadSceneOnDeath = false;
    [SerializeField] private string winSceneName = "Reussite";
    [SerializeField] private GameObject deathEffect;

    private bool dead = false;
    private MaterialPropertyBlock block;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();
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

        if (bossFight != null)
            bossFight.OnBossDied();

        if (deathEffect != null)
            deathEffect.SetActive(true);

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);

        Debug.Log("[Boss] Crabe mort.");

        if (loadSceneOnDeath)
            SceneManager.LoadScene(winSceneName);
    }

    // La barre se reduit par l'ECHELLE (compatible avec Image Type = Sliced)
    private void UpdateBar()
    {
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (fillImage == null) return;

        RectTransform rt = fillImage.rectTransform;

        // Le bord gauche reste fixe : la barre se vide vers la droite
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
