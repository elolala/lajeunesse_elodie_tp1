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
    [SerializeField] private GameObject[] showOnEnd;

    [Header("Timeline a desactiver")]
    [SerializeField] private GameObject timelineObject;

    [Header("Joueur a remettre")]
    [SerializeField] private GameObject playerToShow;

    [Header("Boss fight")]
    [SerializeField] private CrabBossFight bossFight;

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

        Debug.Log("[CutsceneEnd][Start] bossFight=" + (bossFight != null ? bossFight.name : "NULL"));

        director.stopped += OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector d)
    {
        if (finished) return;
        finished = true;

        Debug.Log("[CutsceneEnd] Timeline terminee.");

        if (hideOnEnd != null)
        {
            foreach (GameObject go in hideOnEnd)
            {
                if (go != null)
                {
                    go.SetActive(false);
                    Debug.Log("[CutsceneEnd] Cache : " + go.name);
                }
            }
        }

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

        if (playerToShow != null)
            playerToShow.SetActive(true);

        if (bossFight != null)
        {
            Debug.Log("[CutsceneEnd] Appel de StartFight().");
            bossFight.StartFight();
        }
        else
        {
            Debug.LogWarning("[CutsceneEnd] bossFight est NULL : le combat ne demarrera pas. Glisse le crabe dans le champ Boss Fight.");
        }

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
