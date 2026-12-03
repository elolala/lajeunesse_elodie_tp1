using UnityEngine;

public class CannonHighlight : MonoBehaviour
{
    [Header("Highlight")]
    [SerializeField] private Color highlightColor = new Color(0f, 1f, 0.3f, 1f);
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float minAlpha = 0.35f;
    [SerializeField] private float maxAlpha = 1f;

    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private bool highlighted = false;

    void Start()
    {
        // Tous les meshes de ce canon
        renderers = GetComponentsInChildren<Renderer>();

        if (block == null)
            block = new MaterialPropertyBlock();
    }

    public void SetHighlight(bool value)
    {
        if (highlighted == value) return;

        highlighted = value;

        if (!highlighted)
            ClearHighlight();
        else
            ApplyHighlight(maxAlpha);
    }

    void Update()
    {
        if (!highlighted) return;

        // Pulsation douce pour attirer l'oeil
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed);
        float a = Mathf.Lerp(minAlpha, maxAlpha, pulse);

        ApplyHighlight(a);
    }

    private void ApplyHighlight(float alpha)
    {
        if (renderers == null) return;

        Color c = highlightColor;
        c.a = alpha;

        foreach (var r in renderers)
        {
            if (r == null) continue;

            r.GetPropertyBlock(block);
            block.SetColor("_BaseColor", c);
            block.SetColor("_Color", c);
            block.SetColor("_EmissionColor", c * 1.5f);   // petit glow
            r.SetPropertyBlock(block);
        }
    }

    private void ClearHighlight()
    {
        if (renderers == null) return;

        foreach (var r in renderers)
        {
            if (r == null) continue;

            r.SetPropertyBlock(null);   // retour aux materiaux d'origine
        }
    }

    void OnDisable()
    {
        ClearHighlight();
    }
}
