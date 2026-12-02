using System.Collections;
using UnityEngine;

public class BombAttack : MonoBehaviour
{
    [Header("Cercles")]
    [SerializeField] private GameObject telegraphPrefab;
    [SerializeField] private float interval = 1f;          // un largage toutes les X secondes
    [SerializeField] private int bombsPerWave = 3;         // cercles par salve

    [Header("Delai")]
    [SerializeField] private float startDelay = 2f;        // attente avant le premier cercle

    [Header("Arene")]
    [SerializeField] private BossArena arena;
    [SerializeField] private float edgeMargin = 0.95f;

    [Header("Cible")]
    [SerializeField] private Transform playerTarget;

    [Header("Melange des distances")]
    [Tooltip("Proportion de bombes qui tombent PRES du joueur (0 a 1)")]
    [SerializeField, Range(0f, 1f)] private float closeRatio = 0.4f;
    [Tooltip("Rayon de la zone proche")]
    [SerializeField] private float closeRadius = 2.5f;
    [Tooltip("Rayon de la zone moyenne")]
    [SerializeField] private float midRadius = 8f;
    [SerializeField] private float avoidPlayerRadius = 0.6f;

    [Header("Sol")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundRayHeight = 10f;

    private bool running = false;

    void Start()
    {
        if (playerTarget == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) playerTarget = go.transform;
        }

        Debug.Log("[BombAttack][Start] telegraphPrefab=" + (telegraphPrefab != null ? telegraphPrefab.name : "NULL")
                  + " | arena=" + (arena != null ? "OK" : "NULL")
                  + " | playerTarget=" + (playerTarget != null ? playerTarget.name : "NULL"));
    }

    public void StartAttack()
    {
        if (running) return;

        running = true;
        StartCoroutine(StartWithDelay());
    }

    private IEnumerator StartWithDelay()
    {
        Debug.Log("[BombAttack] Largage dans " + startDelay + "s...");
        yield return new WaitForSeconds(startDelay);

        if (!running) yield break;

        Debug.Log("[BombAttack] Debut du largage.");
        StartCoroutine(SpawnLoop());
    }

    public void StopAttack()
    {
        running = false;
        StopAllCoroutines();
        Debug.Log("[BombAttack] Arret du largage.");
    }

    private IEnumerator SpawnLoop()
    {
        while (running)
        {
            for (int i = 0; i < bombsPerWave; i++)
                SpawnBomb();

            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnBomb()
    {
        if (telegraphPrefab == null)
        {
            Debug.LogWarning("[BombAttack] telegraphPrefab est NULL : rien a poser.");
            return;
        }

        Vector3 c = arena != null ? arena.Center : transform.position;
        float r = arena != null ? arena.Radius : 10f;

        Vector3 p = playerTarget != null ? playerTarget.position : c;

        Vector2 offset;
        float roll = Random.value;

        if (roll < closeRatio)
        {
            // PROCHE : grappe autour du joueur
            offset = PushAwayFromPlayer(Random.insideUnitCircle * closeRadius);
            PlaceBomb(p + new Vector3(offset.x, 0f, offset.y), c, r);
        }
        else if (roll < closeRatio + (1f - closeRatio) * 0.5f)
        {
            // MOYEN : couronne entre closeRadius et midRadius
            float angle = Random.value * Mathf.PI * 2f;
            float dist = Random.Range(closeRadius, midRadius);
            offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;
            PlaceBomb(p + new Vector3(offset.x, 0f, offset.y), c, r);
        }
        else
        {
            // LOIN : purement aleatoire dans l'arene
            offset = Random.insideUnitCircle * (r * edgeMargin);
            PlaceBomb(new Vector3(c.x + offset.x, c.y, c.z + offset.y), c, r);
        }
    }

    private Vector2 PushAwayFromPlayer(Vector2 offset)
    {
        if (offset.magnitude >= avoidPlayerRadius)
            return offset;

        Vector2 dir = offset.sqrMagnitude > 0.001f ? offset.normalized : Vector2.right;
        return dir * avoidPlayerRadius;
    }

    private void PlaceBomb(Vector3 target, Vector3 c, float r)
    {
        Vector3 flat = new Vector3(target.x - c.x, 0f, target.z - c.z);
        if (flat.magnitude > r * edgeMargin)
        {
            Vector3 clamped = c + flat.normalized * (r * edgeMargin);
            target = new Vector3(clamped.x, target.y, clamped.z);
        }

        RaycastHit hit = default;
        bool touched = Physics.Raycast(new Vector3(target.x, target.y + groundRayHeight, target.z),
                                       Vector3.down, out hit, groundRayHeight * 3f, groundMask);

        if (touched)
            target = hit.point;

        Instantiate(telegraphPrefab, target, Quaternion.identity);
    }
}
