using UnityEngine;
using UnityEngine.UI;

public class CrabHealth : MonoBehaviour
{
    [Header("Vie")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("UI")]
    [SerializeField] private GameObject healthBarRoot;   // le Canvas ou le conteneur de la barre
    [SerializeField] private Image fillImage;            // l'image ROUGE (Fill)
    [SerializeField] private Image backgroundImage;      // l'image de fond (optionnel)

    [Header("Couleurs")]
    [SerializeField] private Color fullColor = Color.red;
    [SerializeField] private Color lowColor = new Color(0.6f, 0f, 0f);

    [Header("Options")]
    [SerializeField] private bool hideWhenFull = false;
    [SerializeField] private bool hideOnDeath = false;

    private bool dead = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;

        currentHealth -= amount;

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            dead = true;

            if (hideOnDeath && healthBarRoot != null)
                healthBarRoot.SetActive(false);
        }

        UpdateBar();
    }

    public void Heal(float amount)
    {
        if (dead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateBar();
    }

    private void UpdateBar()
    {
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (fillImage != null)
        {
            fillImage.fillAmount = ratio;
            fillImage.color = Color.Lerp(lowColor, fullColor, ratio);
        }

        if (healthBarRoot != null && hideWhenFull)
            healthBarRoot.SetActive(ratio < 1f);
    }
}
