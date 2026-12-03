using UnityEngine;
using UnityEngine.InputSystem;

public class CollisionDebug : MonoBehaviour
{
    [Header("Test")]
    [SerializeField] private Key testKey = Key.T;
    [SerializeField] private float checkRadius = 3f;
    [SerializeField] private float logInterval = 1f;

    private CharacterController cc;
    private Rigidbody rb;
    private float lastLog;

    void Start()
    {
        cc = GetComponentInChildren<CharacterController>(true);
        rb = GetComponentInChildren<Rigidbody>(true);

        Debug.Log("=== COLLISION DEBUG START ===");
        Debug.Log("[Debug] CharacterController = " + (cc != null ? cc.name + " sur " + cc.transform.name : "INTROUVABLE"));
        Debug.Log("[Debug] Rigidbody = " + (rb != null ? rb.name + " | kinematic=" + rb.isKinematic : "AUCUN"));

        if (cc != null)
        {
            Debug.Log("[Debug] CC | radius=" + cc.radius
                      + " | height=" + cc.height
                      + " | skinWidth=" + cc.skinWidth
                      + " | minMoveDistance=" + cc.minMoveDistance
                      + " | center=" + cc.center
                      + " | enabled=" + cc.enabled);
        }

        // Tous les colliders autour du joueur
        var all = FindObjectsOfType<Collider>(true);
        Debug.Log("[Debug] Colliders dans la scene : " + all.Length);
    }

    void Update()
    {
        // Test manuel : appuie sur T pour scanner autour du joueur
        if (Keyboard.current != null && Keyboard.current[testKey].wasPressedThisFrame)
            ScanAround();

        // Log periodique si le joueur bouge
        if (Time.time - lastLog < logInterval) return;
        lastLog = Time.time;

        if (cc == null) return;

        // Le Character Controller touche-t-il quelque chose ?
        Vector3 p = cc.transform.position + cc.center;
        Collider[] hits = Physics.OverlapSphere(p, cc.radius + cc.skinWidth + 0.1f);

        if (hits.Length > 0)
        {
            string names = "";
            foreach (var h in hits)
            {
                if (h == cc) continue;
                if (h.isTrigger) continue;
                names += h.name + " (" + h.GetType().Name + ", layer " + LayerMask.LayerToName(h.gameObject.layer) + ") | ";
            }

            if (names != "")
                Debug.Log("[Debug] CONTACT avec : " + names);
        }
    }

    private void ScanAround()
    {
        Vector3 p = cc != null ? cc.transform.position : transform.position;

        Debug.Log("=== SCAN AUTOUR DE " + p + " ===");

        Collider[] hits = Physics.OverlapSphere(p, checkRadius);

        if (hits.Length == 0)
        {
            Debug.Log("[Debug] Aucun collider dans un rayon de " + checkRadius);
            return;
        }

        foreach (var h in hits)
        {
            Renderer r = h.GetComponent<Renderer>();
            Bounds b = h.bounds;

            Debug.Log("[Debug] " + h.name
                      + " | type=" + h.GetType().Name
                      + " | isTrigger=" + h.isTrigger
                      + " | enabled=" + h.enabled
                      + " | layer=" + LayerMask.LayerToName(h.gameObject.layer)
                      + " | bounds min=" + b.min.ToString("F1")
                      + " max=" + b.max.ToString("F1"));
        }
    }
}
