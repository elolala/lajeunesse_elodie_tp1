using UnityEngine;

public class BombTelegraph : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float telegraphTime = 3f;

    [Header("Visuel")]
    [SerializeField] private Transform ringVisual;
    [SerializeField] private float startScale = 0.1f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] private float hitRadius = 2f;

    [Header("Impact")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip impactSound;

    private float timer = 0f;
    private bool exploded = false;

    void Start()
    {
        if (ringVisual != null)
            ringVisual.localScale = Vector3.one * startScale;
    }

    void Update()
    {
        if (exploded) return;

        timer += Time.deltaTime;

        float p = Mathf.Clamp01(timer / telegraphTime);

        if (ringVisual != null)
            ringVisual.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, p);

        if (timer >= telegraphTime)
            Explode();
    }

    private void Explode()
    {
        exploded = true;

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        if (impactSound != null)
            AudioSource.PlayClipAtPoint(impactSound, transform.position);

        Collider[] hits = Physics.OverlapSphere(transform.position, hitRadius);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;

            if (PlayerLives.Instance != null)
            {
                PlayerLives.Instance.LoseLife();
                Debug.Log("[Bombe] Le joueur perd une vie.");
            }

            break;
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
