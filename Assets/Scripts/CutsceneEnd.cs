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

    [Header("Timeline a desactiver")]
    [SerializeField] private GameObject timelineObject;

    [Header("Joueur")]
    [SerializeField] private MonoBehaviour playerController;   // ThirdPersonController
    [SerializeField] private Rigidbody playerRigidbody;        // Rigidbody de PlayerArmature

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

        // Le joueur reprend le controle
        if (playerRigidbody != null)
            playerRigidbody.linearVelocity = Vector3.zero;

        if (playerController != null)
            playerController.enabled = true;

        Debug.Log("[CutsceneEnd] Le joueur reprend le controle.");

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log("[CutsceneEnd] On reste dans la scene.");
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
