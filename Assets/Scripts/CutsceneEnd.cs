using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class CutsceneEnd : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;

    [Header("Scene suivante (vide = rester sur place)")]
    [SerializeField] private string nextSceneName = "";

    [Header("Elements a cacher a la fin")]
    [SerializeField] private GameObject[] hideOnEnd;

    [Header("Elements a afficher a la fin")]
    [SerializeField] private GameObject[] showOnEnd;    // glisse HealthBarBG ici

    [Header("Timeline a desactiver")]
    [SerializeField] private GameObject timelineObject;

    [Header("Joueur a remettre")]
    [SerializeField] private GameObject playerToShow;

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

        director.stopped += OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector d)
    {
        if (finished) return;
        finished = true;

        // 1. On eteint ce qui doit disparaitre
        if (hideOnEnd != null)
        {
            foreach (GameObject go in hideOnEnd)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }

        // 2. On allume ce qui doit apparaitre (barre de vie du boss)
        if (showOnEnd != null)
        {
            foreach (GameObject go in showOnEnd)
            {
                if (go != null)
                {
                    go.SetActive(true);
                    Debug.Log("[CutsceneEnd] Affiche : " + go.name);
                }
            }
        }

        if (timelineObject != null)
            timelineObject.SetActive(false);

        // 3. Le joueur revient
        if (playerToShow != null)
            playerToShow.SetActive(true);

        Debug.Log("[CutsceneEnd] Fin de cutscene.");

        if (string.IsNullOrEmpty(nextSceneName))
            return;

        SceneManager.LoadScene(nextSceneName);
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineFinished;
    }
}
