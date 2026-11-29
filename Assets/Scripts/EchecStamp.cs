using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EchecStamp : MonoBehaviour
{
    [Header("Visuel")]
    [SerializeField] private RectTransform stampImage;   // l'image ECHEC
    [SerializeField] private CanvasGroup stampGroup;     // CanvasGroup sur la meme image

    [Header("Couleur")]
    [SerializeField] private Color stampColor = new Color(0.85f, 0.85f, 0.85f, 1f);

    [Header("Reglages")]
    [SerializeField] private float delay = 0.4f;          // attente avant l'impact
    [SerializeField] private float dropDuration = 0.12f;  // duree de la chute
    [SerializeField] private float startScale = 3.5f;     // taille de depart (tres grand)
    [SerializeField] private float finalScale = 2.5f;     // taille finale du tampon
    [SerializeField] private float overshoot = 0.85f;     // ecrasement (0.85 = 15% plus petit)
    [SerializeField] private float settleDuration = 0.1f;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 18f;

    [Header("Suite")]
    [SerializeField] private bool showRestartAfter = true;
    [SerializeField] private GameObject restartButton;

    private Vector3 targetScale;

    void Start()
    {
        if (stampImage == null || stampGroup == null)
        {
            Debug.LogWarning("EchecStamp : Stamp Image ou Stamp Group non assigne.");
            return;
        }

        targetScale = Vector3.one * finalScale;

        // Couleur delavee
        Image img = stampImage.GetComponent<Image>();
        if (img != null)
            img.color = stampColor;

        // Etat initial : invisible et tres grand
        stampGroup.alpha = 0f;
        stampImage.localScale = targetScale * startScale;
        stampImage.localRotation = Quaternion.Euler(0f, 0f, -12f);

        if (restartButton != null)
            restartButton.SetActive(false);

        StartCoroutine(StampRoutine());
    }

    private IEnumerator StampRoutine()
    {
        // 1. Attente avant l'impact
        yield return new WaitForSeconds(delay);

        // 2. Chute : le tampon se retrecit d'un coup et devient opaque
        stampGroup.alpha = 1f;
        float t = 0f;
        while (t < dropDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / dropDuration);
            float eased = p * p; // accelere vers la fin

            stampImage.localScale = Vector3.Lerp(targetScale * startScale, targetScale, eased);
            yield return null;
        }

        // 3. Impact : ecrasement + tremblement
        stampImage.localScale = new Vector3(
            targetScale.x / overshoot,
            targetScale.y * overshoot,
            targetScale.z);

        Vector3 basePos = stampImage.anchoredPosition;
        float s = 0f;
        while (s < shakeDuration)
        {
            s += Time.deltaTime;
            float fade = 1f - (s / shakeDuration);

            Vector2 offset = Random.insideUnitCircle * shakeStrength * fade;
            stampImage.anchoredPosition = basePos + (Vector3)offset;
            yield return null;
        }
        stampImage.anchoredPosition = basePos;

        // 4. Retour a la taille normale
        Vector3 squashed = stampImage.localScale;
        t = 0f;
        while (t < settleDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / settleDuration);
            stampImage.localScale = Vector3.Lerp(squashed, targetScale, p);
            yield return null;
        }
        stampImage.localScale = targetScale;

        // 5. Bouton Recommencer
        if (showRestartAfter && restartButton != null)
            restartButton.SetActive(true);
    }

    public void Recommencer()
    {
        SceneManager.LoadScene("labyrinthe");
    }
}
