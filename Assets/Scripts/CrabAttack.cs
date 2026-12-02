using UnityEngine;

public class CrabAttack : MonoBehaviour
{
    [Header("Degats")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private float hitCooldown = 2f;

    [Header("Detection")]
    [SerializeField] private float attackRange = 4f;
    [SerializeField] private string playerTag = "Player";

    [Header("Effets")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private Animator crabAnimator;
    [SerializeField] private string attackTriggerName = "Attack";

    private float lastHitTime = -99f;
    private Transform player;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        GameObject go = GameObject.FindGameObjectWithTag(playerTag);
        if (go != null)
            player = go.transform;
    }

    void Update()
    {
        if (player == null) return;
        if (Time.time - lastHitTime < hitCooldown) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            Hit();
        }
    }

    private void Hit()
    {
        lastHitTime = Time.time;

        if (crabAnimator != null && !string.IsNullOrEmpty(attackTriggerName))
            crabAnimator.SetTrigger(attackTriggerName);

        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);

        var lives = FindObjectOfType<PlayerLives>();
        if (lives != null)
        {
            lives.LoseLife();
            Debug.Log("[CrabAttack] Le joueur perd une vie.");
        }
    }
}
