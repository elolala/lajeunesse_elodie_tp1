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

    [Header("Elements a cacher au skip")]
    [SerializeField] private GameObject[] hideOnSkip;

    [Header("Timeline a desactiver")]
    [SerializeField] private GameObject timelineObject;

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
        if (finished || !enabled) return;
        if (Time.time - startTime < minDelay) return;

        if (Keyboard.current != null && Keyboard.current[skipKey].wasPressedThisFrame)
        {
            if (director.state == PlayState.Playing)
                director.Stop();
            else
                OnTimelineStopped(director);
        }
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        if (finished) return;
        finished = true;

        // On eteint la bulle et tout ce qui est liste
        if (hideOnSkip != null)
        {
            foreach (GameObject go in hideOnSkip)
            {
                if (go != null)
                {
                    go.SetActive(false);
                    Debug.Log("[CutsceneSkip] Cache : " + go.name);
                }
            }
        }

        if (timelineObject != null)
            timelineObject.SetActive(false);

        Debug.Log("[CutsceneSkip] Cutscene sautee.");
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineStopped;
    }
}
