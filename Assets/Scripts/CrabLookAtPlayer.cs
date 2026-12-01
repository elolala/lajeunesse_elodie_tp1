using UnityEngine;

public class CrabLookAtPlayer : MonoBehaviour
{
    [Header("Cible")]
    [SerializeField] private Transform player;

    [Header("Rotation")]
    [SerializeField] private float turnSpeed = 5f;          // vitesse de rotation
    [SerializeField] private float lookDistance = 25f;      // distance max de detection
    [SerializeField] private float maxAngle = 90f;          // angle max (90 = ne se retourne jamais)
    [SerializeField] private bool rotateOnlyWhenMoving = true;

    [Header("Axe")]
    [SerializeField] private bool freezeY = true;           // ne tourne qu'autour de Y (recommande)

    [Header("Mouvement du joueur")]
    [SerializeField] private float moveThreshold = 0.01f;   // vitesse mini pour etre "en mouvement"

    private Vector3 lastPlayerPos;
    private bool playerMoving = false;

    void Start()
    {
        if (player == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null)
                player = go.transform;
        }

        if (player != null)
            lastPlayerPos = player.position;
    }

    void Update()
    {
        if (player == null)
            return;

        // Est-ce que le joueur bouge ?
        float moved = Vector3.Distance(player.position, lastPlayerPos);
        playerMoving = moved > moveThreshold;
        lastPlayerPos = player.position;

        if (rotateOnlyWhenMoving && !playerMoving)
            return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.sqrMagnitude > lookDistance * lookDistance)
            return;

        if (toPlayer.sqrMagnitude < 0.0001f)
            return;

        // Direction voulue
        Quaternion targetRot = Quaternion.LookRotation(toPlayer.normalized);

        if (freezeY)
        {
            Vector3 e = targetRot.eulerAngles;
            targetRot = Quaternion.Euler(0f, e.y, 0f);
        }

        // On limite l'angle par rapport a la direction de depart
        Vector3 euler = targetRot.eulerAngles;
        float y = euler.y;

        if (maxAngle < 180f)
        {
            float delta = Mathf.DeltaAngle(transform.eulerAngles.y, y);

            // On stocke l'orientation d'origine dans le premier enfant ou on la fixe au Start
            delta = Mathf.Clamp(delta, -maxAngle, maxAngle);
            y = transform.eulerAngles.y + delta;
            targetRot = Quaternion.Euler(0f, y, 0f);
        }

        // Rotation douce
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            turnSpeed * Time.deltaTime);
    }
}
