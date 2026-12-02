using UnityEngine;

public class BossArena : MonoBehaviour
{
    [Header("Zone")]
    [SerializeField] private Transform center;          // le crabe ou un objet vide au centre
    [SerializeField] private float radius = 15f;

    [Header("Joueur")]
    [SerializeField] private GameObject playerRoot;     // PlayerArmature

    [Header("Visuel (optionnel)")]
    [SerializeField] private GameObject boundaryVisual; // un anneau au sol

    private bool active = false;

    public bool IsActive { get { return active; } }
    public Vector3 Center { get { return center != null ? center.position : transform.position; } }
    public float Radius { get { return radius; } }

    public void Activate()
    {
        active = true;

        if (boundaryVisual != null)
            boundaryVisual.SetActive(true);

        Debug.Log("[Arena] Arène active, rayon = " + radius);
    }

    public void Deactivate()
    {
        active = false;

        if (boundaryVisual != null)
            boundaryVisual.SetActive(false);
    }

    // Ramene le joueur a l'interieur s'il tente de sortir
    void LateUpdate()
    {
        if (!active || playerRoot == null) return;

        Vector3 c = Center;
        Vector3 p = playerRoot.transform.position;

        Vector3 flat = new Vector3(p.x - c.x, 0f, p.z - c.z);

        if (flat.magnitude > radius)
        {
            Vector3 clamped = c + flat.normalized * radius;
            playerRoot.transform.position = new Vector3(clamped.x, p.y, clamped.z);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 c = center != null ? center.position : transform.position;
        Gizmos.DrawWireSphere(c, radius);
    }
}
