using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class CutsceneSkip : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;

    [Header("Reglages")]
    [SerializeField] private Key skipKey = Key.Enter;
    [SerializeField] private float minDelay = 0.5f;

    [Header("Scene suivante")]
    [SerializeField] private string nextSceneName = "ile";

    [Header("Elements a cacher au skip")]
    [SerializeField] private GameObject[] hideOnSkip;

    private float startTime;
    private bool finished = false;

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
        director.stopped += OnTimelineStopped;
    }

    void Update()
    {
        if (finished || !enabled)
            return;

        if (Time.time - startTime < minDelay)
            return;

        if (Keyboard.current != null && Keyboard.current[skipKey].wasPressedThisFrame)
        {
            if (director.state == PlayState.Playing)
                director.Stop();
        }
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        if (finished)
            return;

        finished = true;

        // Eteint la bulle et le texte
        if (hideOnSkip != null)
        {
            foreach (GameObject go in hideOnSkip)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineStopped;
    }
}
