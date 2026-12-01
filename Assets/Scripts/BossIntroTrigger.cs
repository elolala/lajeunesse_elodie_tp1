using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class BossIntroTrigger : MonoBehaviour
{
    [Header("Cutscene")]
    [SerializeField] private PlayableDirector intro;
    [SerializeField] private BossIntroMusic music;
    [SerializeField] private bool onlyOnce = true;

    [Header("Joueur")]
    [SerializeField] private GameObject playerToHide;   // glisse PlayerArmature

    [Header("Crabe")]
    [SerializeField] private MonoBehaviour crabLook;    // CrabLookAtPlayer (petit cercle)

    [Header("Fin de la cutscene")]
    [SerializeField] private float showPlayerBeforeEnd = 2f;

    private bool played = false;
    private bool freezeInputs = false;

    private StarterAssetsInputs inputs;
    private ThirdPersonController ctrl;

    private void Start()
    {
        inputs = FindObjectOfType<StarterAssetsInputs>(true);
        ctrl = FindObjectOfType<ThirdPersonController>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (played && onlyOnce) return;
        if (!other.CompareTag("Player")) return;

        played = true;
        freezeInputs = true;

        // 1. Inputs a zero immediatement
        ZeroInputs();

        // 2. On bloque le controleur
        if (ctrl != null)
            ctrl.enabled = false;

        // 3. On arrete NET le personnage
        if (playerToHide != null)
        {
            var cc = playerToHide.GetComponentInChildren<CharacterController>(true);
            if (cc != null)
            {
                cc.enabled = false;
                cc.enabled = true;
            }

            var rb = playerToHide.GetComponentInChildren<Rigidbody>(true);
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // 4. Le crabe arrete de tourner vers le joueur
        if (crabLook != null)
            crabLook.enabled = false;

        // 5. On cache le singe
        if (playerToHide != null)
            playerToHide.SetActive(false);

        // 6. Musique + timeline
        if (music != null)
            music.PlayIntroMusic();
        else if (intro != null)
        {
            intro.gameObject.SetActive(true);
            intro.Play();
        }

        if (intro != null)
            StartCoroutine(ShowPlayerNearEnd());
    }

    // Pendant toute la cutscene : on ecrase les inputs a chaque frame
    private void LateUpdate()
    {
        if (!freezeInputs)
            return;

        ZeroInputs();
    }

    private void ZeroInputs()
    {
        if (inputs == null)
            return;

        inputs.move = Vector2.zero;
        inputs.look = Vector2.zero;
        inputs.jump = false;
        inputs.sprint = false;
    }

    private IEnumerator ShowPlayerNearEnd()
    {
        double duration = intro.playableAsset != null ? intro.playableAsset.duration : 0.0;
        float wait = Mathf.Max(0f, (float)duration - showPlayerBeforeEnd);

        yield return new WaitForSeconds(wait);

        // 1. Le singe revient
        if (playerToHide != null)
            playerToHide.SetActive(true);

        // 2. On annule la velocite residuelle
        if (playerToHide != null)
        {
            var cc = playerToHide.GetComponentInChildren<CharacterController>(true);
            if (cc != null)
            {
                cc.enabled = false;
                cc.enabled = true;
            }

            var rb = playerToHide.GetComponentInChildren<Rigidbody>(true);
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // 3. Le crabe reprend son suivi
        if (crabLook != null)
            crabLook.enabled = true;

        // 4. On relache le verrou
        ZeroInputs();
        freezeInputs = false;

        if (ctrl != null)
            ctrl.enabled = true;

        Debug.Log("[BossIntroTrigger] Joueur reactive, crabe reactive.");
    }
}
