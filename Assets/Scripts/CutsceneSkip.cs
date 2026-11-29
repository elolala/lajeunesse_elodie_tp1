using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class CutsceneSkip : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;

    [Header("Reglages")]
    [SerializeField] private Key skipKey = Key.Enter;
    [SerializeField] private float minDelay = 0.5f;      // empeche le skip instantane

    [Header("Optionnel")]
    [SerializeField] private GameObject skipHint;         // texte "Entree pour passer"
    [SerializeField] private float hintHideTime = 3f;     // le hint disparait apres N secondes

    private float startTime;
    private bool skipped = false;

    void Start()
    {
        if (director == null)
            director = GetComponent<PlayableDirector>();

        if (director == null)
        {
            Debug.LogWarning("CutsceneSkip : aucun PlayableDirector trouve.");
            enabled = false;
            return;
        }

        startTime = Time.time;

        // S'abonne a la fin de la timeline
        director.stopped += OnTimelineStopped;

        if (skipHint != null)
            StartCoroutine(HideHint());
    }

    void Update()
    {
        if (skipped || !enabled)
            return;

        // Delai minimum avant de pouvoir passer
        if (Time.time - startTime < minDelay)
            return;

        if (Keyboard.current != null && Keyboard.current[skipKey].wasPressedThisFrame)
        {
            Skip();
        }
    }

    private void Skip()
    {
        skipped = true;

        if (director != null && director.state == PlayState.Playing)
            director.Stop();   // Stop() declenche l'evenement stopped
        else
            OnTimelineStopped(director);
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        // Ici : ce qui doit se passer apres la cutscene.
        // Si ta timeline lance deja une autre scene via un Signal,
        // tu peux laisser cette methode vide.

        if (skipHint != null)
            skipHint.SetActive(false);

        // Decommente si tu veux charger la scene suivante manuellement :
        // UnityEngine.SceneManagement.SceneManager.LoadScene("ile");
    }

    private System.Collections.IEnumerator HideHint()
    {
        yield return new WaitForSeconds(hintHideTime);

        if (skipHint != null)
            skipHint.SetActive(false);
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineStopped;
    }
}
