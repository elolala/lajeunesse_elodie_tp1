using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    [Header("Eau")]
    [SerializeField] private LayerMask waterMask;
    [SerializeField] private float waterCheckDepth = 0.5f;

    [Header("Respawn")]
    [SerializeField] private float searchRadius = 60f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float minGroundHeight = 4f;      // ignore la plage et le fond marin
    [SerializeField] private float inlandOffset = 4f;         // recule vers l'interieur des terres
    [SerializeField] private float heightOffset = 1f;
    [SerializeField] private AudioClip splashSound;

    [Header("Securite")]
    [SerializeField] private Transform fallbackPoint;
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

            if (controller == null)
                Debug.LogWarning("[WaterRespawn] CharacterController introuvable : le saut peut casser apres un respawn.");
        }
        else
        {
            Debug.LogWarning("[WaterRespawn] Aucun objet avec le tag Player.");
        }
    }

    void Update()
    {
        if (player == null || searching) return;
        if (Time.time - lastRespawnTime < cooldown) return;

        Vector3 origin = player.transform.position;

        bool inWater = Physics.Raycast(origin + Vector3.up * 2f, Vector3.down,
                                       out RaycastHit waterHit, 6f, waterMask);

        if (!inWater) return;
        if (waterHit.point.y > origin.y - waterCheckDepth) return;

        searching = true;
        StartCoroutine(RespawnRoutine(origin));
    }

    private System.Collections.IEnumerator RespawnRoutine(Vector3 from)
    {
        Vector3 target;

        if (FindNearestGround(from, out target))
        {
            Debug.Log("[WaterRespawn] Terrain trouve a " + target);
        }
        else if (fallbackPoint != null)
        {
            target = fallbackPoint.position;
            Debug.LogWarning("[WaterRespawn] Aucun terrain valide, point de secours utilise.");
        }
        else
        {
            target = from;
            Debug.LogWarning("[WaterRespawn] Aucun terrain et aucun point de secours.");
        }

        target += Vector3.up * heightOffset;

        // 1. On coupe le controller (obligatoire pour teleporter proprement)
        if (controller != null)
            controller.enabled = false;

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        yield return null;

        // 2. Deplacement
        player.transform.position = target;

        yield return null;

        // 3. Reactivation du controller
        if (controller != null)
            controller.enabled = true;

        if (splashSound != null)
            AudioSource.PlayClipAtPoint(splashSound, target, 1f);

        lastRespawnTime = Time.time;
        searching = false;

        Debug.Log("[WaterRespawn] Joueur respawn sur le terrain le plus proche.");
    }

    private bool FindNearestGround(Vector3 from, out Vector3 result)
    {
        result = from;

        // 1. Terrain juste sous lui ?
        if (Physics.Raycast(from + Vector3.up * 5f, Vector3.down, out RaycastHit direct,
                            15f, groundMask))
        {
            if (direct.point.y >= minGroundHeight)
            {
                result = PushInland(direct.point, from);
                return true;
            }
        }

        // 2. Sinon on tourne en cercle, du plus proche au plus loin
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
                    if (hit.point.y < minGroundHeight) continue;

                    result = PushInland(hit.point, from);
                    return true;
                }
            }
        }

        return false;
    }

    // Recule le point de respawn vers l'interieur des terres,
    // pour ne pas reapparaitre au bord de l'eau
    private Vector3 PushInland(Vector3 point, Vector3 from)
    {
        Vector3 away = point - from;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
            return point;

        return point + away.normalized * inlandOffset;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
    }
}
