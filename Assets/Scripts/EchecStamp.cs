using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EchecStamp : MonoBehaviour
{
    [Header("Visuel")]
    [SerializeField] private RectTransform stampImage;
    [SerializeField] private CanvasGroup stampGroup;

    [Header("Couleur")]
    [SerializeField] private Color stampColor = new Color(0.85f, 0.85f, 0.85f, 1f);

    [Header("Reglages")]
    [SerializeField] private float delay = 0.4f;
    [SerializeField] private float dropDuration = 0.12f;
    [SerializeField] private float startScale = 3.5f;
    [SerializeField] private float finalScale = 2.5f;
    [SerializeField] private float overshoot = 0.85f;
    [SerializeField] private float settleDuration = 0.1f;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 18f;

    [Header("Camera Shake")]
    [SerializeField] private Camera shakeCamera;
    [SerializeField] private float cameraShakeStrength = 0.25f;
    [SerializeField] private float cameraShakeRotation = 2f;
    [SerializeField] private RectTransform shakeCanvas;

    [Header("Bouton Recommencer")]
    [SerializeField] private GameObject restartButton;
    [SerializeField] private float buttonDelay = 0.25f;
    [SerializeField] private float buttonPopDuration = 0.5f;
    [SerializeField] private float buttonStartScale = 0f;
    [SerializeField] private float buttonOvershoot = 1.25f;

    private Vector3 targetScale;
    private Vector3 cameraBasePos;
    private Quaternion cameraBaseRot;
    private Vector3 buttonBaseScale;

    void Start()
    {
        if (stampImage == null || stampGroup == null)
        {
            Debug.LogWarning("EchecStamp : Stamp Image ou Stamp Group non assigne.");
            return;
        }

        targetScale = Vector3.one * finalScale;

        Image img = stampImage.GetComponent<Image>();
        if (img != null)
            img.color = stampColor;

        if (shakeCamera == null)
            shakeCamera = Camera.main;

        if (shakeCamera != null)
        {
            cameraBasePos = shakeCamera.transform.localPosition;
            cameraBaseRot = shakeCamera.transform.localRotation;
        }

        stampGroup.alpha = 0f;
        stampImage.localScale = targetScale * startScale;
        stampImage.localRotation = Quaternion.Euler(0f, 0f, -12f);

        // --- Diagnostic ---
        if (restartButton != null)
        {
            Debug.Log("Start - bouton actif ? " + restartButton.activeSelf);
            buttonBaseScale = restartButton.transform.localScale;
            restartButton.SetActive(false);
        }
        else
        {
            Debug.Log("Start - restartButton est NULL");
        }

        StartCoroutine(StampRoutine());
    }

    private IEnumerator StampRoutine()
    {
        yield return new WaitForSeconds(delay);

        // Chute du tampon
        stampGroup.alpha = 1f;
        float t = 0f;
        while (t < dropDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / dropDuration);
            float eased = p * p;

            stampImage.localScale = Vector3.Lerp(targetScale * startScale, targetScale, eased);
            yield return null;
        }

        // Impact : ecrasement + shake
        stampImage.localScale = new Vector3(
            targetScale.x / overshoot,
            targetScale.y * overshoot,
            targetScale.z);

        StartCoroutine(ShakeCamera());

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

        // Retour a la taille normale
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

        // --- Diagnostic ---
        Debug.Log("Avant PopButton - bouton actif ? " + restartButton.activeSelf);

        // Apparition du bouton : une seule fois, apres l'impact.
        yield return StartCoroutine(PopButton());
    }

    private IEnumerator PopButton()
    {
        RectTransform rt = restartButton.GetComponent<RectTransform>();
        if (rt == null)
            yield break;

        yield return new WaitForSeconds(buttonDelay);

        // C'est ICI et nulle part ailleurs que le bouton s'allume.
        restartButton.SetActive(true);

        rt.localScale = buttonBaseScale * buttonStartScale;

        CanvasGroup cg = restartButton.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = restartButton.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        float t = 0f;
        while (t < buttonPopDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / buttonPopDuration);

            float scaleFactor = 1f
                + (buttonOvershoot - 1f) * Mathf.Sin(p * Mathf.PI) * (1f - p)
                - 0.12f * Mathf.Sin(p * Mathf.PI * 3f) * (1f - p);

            rt.localScale = buttonBaseScale * Mathf.Lerp(buttonStartScale, scaleFactor, p);
            cg.alpha = Mathf.Lerp(0f, 1f, p * 2f);

            yield return null;
        }

        rt.localScale = buttonBaseScale;
        cg.alpha = 1f;
    }

    private IEnumerator ShakeCamera()
    {
        if (shakeCamera == null)
            yield break;

        float s = 0f;
        while (s < shakeDuration)
        {
            s += Time.deltaTime;
            float fade = 1f - (s / shakeDuration);

            Vector2 offset = Random.insideUnitCircle * cameraShakeStrength * fade;
            shakeCamera.transform.localPosition = cameraBasePos + (Vector3)offset;

            float roll = Random.Range(-1f, 1f) * cameraShakeRotation * fade;
            shakeCamera.transform.localRotation = cameraBaseRot * Quaternion.Euler(0f, 0f, roll);

            if (shakeCanvas != null)
                shakeCanvas.anchoredPosition = offset * cameraShakeStrength * 40f * fade;

            yield return null;
        }

        shakeCamera.transform.localPosition = cameraBasePos;
        shakeCamera.transform.localRotation = cameraBaseRot;

        if (shakeCanvas != null)
            shakeCanvas.anchoredPosition = Vector2.zero;
    }

    public void Recommencer()
    {
        SceneManager.LoadScene("labyrinthe");
    }
}
