using UnityEngine;

[ExecuteInEditMode]
public class SeaweedCollider : MonoBehaviour
{
    [Header("Generation")]
    [SerializeField] private float thickness = 1.5f;
    [SerializeField] private float height = 8f;
    [SerializeField] private Vector3 centerOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private bool includeInactive = false;

    [Header("Action")]
    [SerializeField] private bool generate = false;

    void Update()
    {
        if (!generate) return;

        generate = false;
        GenerateColliders();
    }

    [ContextMenu("Generer les colliders")]
    public void GenerateColliders()
    {
        int count = 0;

        foreach (Transform child in transform)
        {
            if (!includeInactive && !child.gameObject.activeSelf) continue;

            // On ne rajoute pas de collider s'il y en a deja un
            if (child.GetComponent<Collider>() != null) continue;

            BoxCollider box = child.gameObject.AddComponent<BoxCollider>();

            box.isTrigger = false;
            box.center = centerOffset;
            box.size = new Vector3(thickness, height, thickness);

            count++;
        }

        Debug.Log("[SeaweedCollider] " + count + " colliders ajoutes sur les enfants de " + name);
    }
}
