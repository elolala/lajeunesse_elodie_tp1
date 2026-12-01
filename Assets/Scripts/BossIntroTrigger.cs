using UnityEngine;
using UnityEngine.Playables;

public class BossIntroTrigger : MonoBehaviour
{
    [Header("Cutscene")]
    [SerializeField] private PlayableDirector intro;
    [SerializeField] private BossIntroMusic music;
    [SerializeField] private bool onlyOnce = true;

    [Header("Blocage du joueur")]
    [SerializeField] private MonoBehaviour playerController;   // ThirdPersonController
    [SerializeField] private Rigidbody playerRigidbody;        // Rigidbody de PlayerArmature

    private bool played = false;

    private void OnTriggerEnter(Collider other)
    {
        if (played && onlyOnce) return;
        if (!other.CompareTag("Player")) return;

        played = true;

        // On fige le singe : il reste visible mais ne repond plus aux touches
        if (playerRigidbody != null)
            playerRigidbody.linearVelocity = Vector3.zero;

        if (playerController != null)
            playerController.enabled = false;

        Debug.Log("[BossIntroTrigger] Joueur bloque, cutscene lancee.");

        // Musique + timeline (PlayIntroMusic lance aussi la Timeline)
        if (music != null)
            music.PlayIntroMusic();
        else if (intro != null)
        {
            intro.gameObject.SetActive(true);
            intro.Play();
        }
    }
}
