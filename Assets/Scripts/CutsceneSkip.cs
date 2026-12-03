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
    [SerializeField] private float skipAheadTime = 3f;

    [Header("Bateau (animation posee sur l'objet)")]
    [SerializeField] private Animator boatAnimator;
    [SerializeField] private string boatStateName = "Move";
    [SerializeField] private float boatNormalizedTime = 0.95f;   // 0.95 = presque a la fin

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
            SkipToEnd();
        }
    }

    private void SkipToEnd()
    {
        // 1. On avance l'animation du bateau presque a la fin de son trajet
        SkipBoat();

        // 2. On avance la timeline pour finir la cutscene
        SkipTimeline();
    }

    private void SkipBoat()
    {
        if (boatAnimator == null)
        {
            Debug.Log("[CutsceneSkip] Aucun Animator de bateau assigne.");
            return;
        }

        int hash = Animator.StringToHash(boatStateName);

        // On cherche l'etat dans toutes les layers, pas seulement la 0
        for (int layer = 0; layer < boatAnimator.layerCount; layer++)
        {
            if (!boatAnimator.HasState(layer, hash)) continue;

            boatAnimator.Play(hash, layer, boatNormalizedTime);
            Debug.Log("[CutsceneSkip] Bateau avance a " + (boatNormalizedTime * 100f) + "% de " + boatStateName
                      + " (layer " + layer + ")");
            return;
        }

        Debug.LogWarning("[CutsceneSkip] Etat '" + boatStateName + "' introuvable dans l'Animator du bateau.");
    }

    private void SkipTimeline()
    {
        if (director == null) return;

        if (director.state != PlayState.Playing)
        {
            OnTimelineStopped(director);
            return;
        }

        double duration = director.playableAsset != null ? director.playableAsset.duration : 0.0;
        double target = duration - skipAheadTime;

        if (target < director.time)
            target = director.time;

        director.time = target;
        director.Evaluate();

        Debug.Log("[CutsceneSkip] Timeline avancee a " + target.ToString("F2")
                  + "s / " + duration.ToString("F2") + "s");
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        if (finished) return;
        finished = true;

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

        Debug.Log("[CutsceneSkip] Cutscene terminee.");
    }

    void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineStopped;
    }
}
