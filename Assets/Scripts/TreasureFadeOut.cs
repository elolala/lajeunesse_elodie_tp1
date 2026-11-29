using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TreasureFadeOut : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float holdBlack = 0.3f;

    [Header("Scene suivante")]
    [SerializeField] private string nextSceneName = "Cutscene2";

    private bool started = false;

    public void PlayFade()
    {
        if (started)
            return;

        started = true;

        if (fadeGroup == null)
        {
            Debug.LogWarning("TreasureFadeOut : Fade Group n'est pas assigne.");
            return;
        }

        fadeGroup.gameObject.SetActive(true);
        fadeGroup.alpha = 0f;

        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        fadeGroup.alpha = 1f;

        yield return new WaitForSeconds(holdBlack);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("TreasureFadeOut : Next Scene Name est vide.");
            yield break;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
