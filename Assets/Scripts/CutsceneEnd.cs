using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutsceneEnd : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;

    [Header("Scene suivante")]
    [SerializeField] private string nextSceneName = "Boss";

    [Header("Elements a cacher a la fin")]
    [SerializeField] private GameObject[] hideOnEnd;

    [Header("Timeline a desactiver")]
    [SerializeField] private GameObject timelineObject;

    private bool finished = false;

    void Start()
    {
        if (director == null)
            director = GetComponent<PlayableDirector>();

        if (director == null)
        {
            Debug.LogWarning("CutsceneEnd : aucun PlayableDirector trouve.");
            enabled = false;
            return;
        }

        // On se declenche a la FIN NATURELLE de la timeline, et seulement la.
        director.stopped += OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector d)
    {
        if (finished)
            return;

        finished = true;

        if (hideOnEnd != null)
        {
            foreach (GameObject go in hideOnEnd)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }

        if (timelineObject != null)
            timelineObject.SetActive(false);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log("CutsceneEnd : Next Scene Name est vide.");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineFinished;
    }
}
