using UnityEngine;

public class CannonManager : MonoBehaviour
{
    public static CannonManager Instance { get; private set; }

    [Header("Canons")]
    [SerializeField] private CannonPrompt cannonA;
    [SerializeField] private CannonPrompt cannonB;

    private CannonPrompt lastUsed;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool CanFire(CannonPrompt cannon)
    {
        if (lastUsed == null) return true;
        return cannon != lastUsed;
    }

    public void RegisterShot(CannonPrompt cannon)
    {
        lastUsed = cannon;
        Debug.Log("[CannonManager] Dernier canon utilise : " + cannon.name);
    }

    public void ResetAlternance()
    {
        lastUsed = null;
    }
}
