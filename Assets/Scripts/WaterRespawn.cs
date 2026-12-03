using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    [Header("Eau")]
    [SerializeField] private LayerMask waterMask;        // le layer de l'eau
    [SerializeField] private float waterCheckDepth = 0.5f;
    [SerializeField] private Transform waterLevel;       // optionnel : un objet au niveau de l'eau

    [Header("Respawn")]
    [SerializeField] private float searchRadius = 30f;   // rayon de recherche du terrain
    [SerializeField] private LayerMask groundMask;       // le layer du terrain
    [SerializeField] private float heightOffset = 1f;    // hauteur au-dessus du sol
    [SerializeField] private AudioClip splashSound;

    [Header("Securite")]
    [SerializeField] private Transform fallbackPoint;    // utilise si rien n'est trouve
    [SerializeField] private float cooldown = 1f;

    private GameObject player;
    private CharacterController controller;
    private Rigidbody rb;
    private float lastRespawnTime = -99f;
    private bool searching = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            controller = player.GetComponentInChildren<CharacterController>(true);
            rb = player.GetComponentInChildren<Rigidbody>(true);
        }
    }

    void Update()
    {
        if (player == null || searching) return;
        if (Time.time - lastRespawnTime < cooldown) return;

        // On part de la position du joueur
        Vector3 origin = player.transform.position;

        // Y a-t-il de l'eau sous ses pieds ?
        bool inWater = Physics.Raycast(origin + Vector3.up * 2f, Vector3.down,
                                       out RaycastHit waterHit, 6f, waterMask);

        if (!inWater) return;

        // On est bien immerge ?
        if (waterHit.point.y > origin.y - waterCheckDepth) return;

        searching = true;
        StartCoroutine(RespawnRoutine(origin));
    }

    private System.Collections.IEnumerator RespawnRoutine(Vector3 from)
    {
        Vector3 target;

        // On cherche le terrain le plus proche, en spirale autour du joueur
        if (FindNearestGround(from, out target))
        {
            // On ne respawn PAS pile au bord : on recule un peu vers l'interieur
            Debug.Log("[WaterRespawn] Terrain trouve a " + target);
        }
        else if (fallbackPoint != null)
        {
            target = fallbackPoint.position;
            Debug.LogWarning("[WaterRespawn] Aucun terrain trouve, point de secours utilise.");
        }
        else
        {
            target = from;
            Debug.LogWarning("[WaterRespawn] Aucun terrain et aucun point de secours.");
        }

        // On decale legerement vers le haut
        target += Vector3.up * heightOffset;

        // 1. On gele le joueur le temps du deplacement
        bool ctrlWasOn = controller != null && controller.enabled;
        if (controller != null) controller.enabled = false;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        yield return null;

        // 2. Deplacement
        player.transform.position = target;

        yield return null;

        // 3. On rend la main
        if (controller != null && ctrlWasOn)
            controller.enabled = true;

        if (splashSound != null)
            AudioSource.PlayClipAtPoint(splashSound, target, 1f);

        lastRespawnTime = Time.time;
        searching = false;

        Debug.Log("[WaterRespawn] Joueur respawn sur le terrain le plus proche.");
    }

    // Cherche le point de terrain le plus proche en testant plusieurs directions
    private bool FindNearestGround(Vector3 from, out Vector3 result)
    {
        result = from;

        // 1. On essaie d'abord s'il y a du terrain juste sous lui
        if (Physics.Raycast(from + Vector3.up * 5f, Vector3.down, out RaycastHit direct,
                            15f, groundMask))
        {
            result = direct.point;
            return true;
        }

        // 2. Sinon, on teste des directions en cercle, du plus proche au plus loin
        int steps = 16;

        for (float radius = 2f; radius <= searchRadius; radius += 2f)
        {
            for (int i = 0; i < steps; i++)
            {
                float angle = (360f / steps) * i * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

                Vector3 probe = from + dir;

                if (Physics.Raycast(probe + Vector3.up * 5f, Vector3.down, out RaycastHit hit,
                                    15f, groundMask))
                {
                    result = hit.point;
                    return true;
                }
            }
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
    }
}
