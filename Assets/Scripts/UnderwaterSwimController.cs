using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class UnderwaterSwimController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float swimSpeed = 4f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float acceleration = 8f;

    [Header("Turning")]
    [SerializeField] private float turnSpeed = 100f;

    [Header("Vertical Movement")]
    [SerializeField] private float verticalSwimSpeed = 3f;

    [Header("Movement Limits")]
    [SerializeField] private Terrain terrainLimit;
    [SerializeField] private float terrainClearance = 0.1f;
    [SerializeField] private bool clampToWorldHeight = false;
    [SerializeField] private float maxWorldHeight = 0f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [Header("Animation Parameters")]
    [SerializeField] private string speedParameter = "SwimSpeed";
    [SerializeField] private string swimmingBoolParameter = "IsSwimming";

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction crouchAction;
    private InputAction sprintAction;

    private Vector3 currentVelocity;
    private int speedParamHash;
    private int swimmingBoolHash;
    private float defaultAnimatorSpeed = 1f;

    public Vector3 CurrentVelocity => currentVelocity;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            Debug.LogError("UnderwaterSwimController requires a PlayerInput component on the same GameObject.");
            enabled = false;
            return;
        }

        InputActionAsset actions = playerInput.actions;
        if (actions == null)
        {
            Debug.LogError("PlayerInput requires an InputActionAsset assigned to provide controls.");
            enabled = false;
            return;
        }

        moveAction = actions.FindAction("Move");
        jumpAction = actions.FindAction("Jump");
        crouchAction = actions.FindAction("Crouch");
        sprintAction = actions.FindAction("Sprint");

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (animator != null)
        {
            animator.applyRootMotion = false;
            defaultAnimatorSpeed = animator.speed;
            speedParamHash = string.IsNullOrEmpty(speedParameter) ? 0 : Animator.StringToHash(speedParameter);
            swimmingBoolHash = string.IsNullOrEmpty(swimmingBoolParameter) ? 0 : Animator.StringToHash(swimmingBoolParameter);
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        crouchAction?.Enable();
        sprintAction?.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        crouchAction?.Disable();
        sprintAction?.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (moveAction == null) return;

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        bool sprinting = sprintAction != null && sprintAction.IsPressed();

        if (Mathf.Abs(moveInput.x) > 0.01f)
            transform.Rotate(0f, moveInput.x * turnSpeed * Time.deltaTime, 0f, Space.World);

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 desiredHorizontal = forward * moveInput.y;

        float ascend = jumpAction != null && jumpAction.IsPressed() ? 1f : 0f;
        float descend = crouchAction != null && crouchAction.IsPressed() ? 1f : 0f;
        float verticalInput = Mathf.Clamp(ascend - descend, -1f, 1f);

        Vector3 desiredVelocity = desiredHorizontal * swimSpeed
                                + Vector3.up * verticalInput * verticalSwimSpeed;

        if (sprinting)
            desiredVelocity *= sprintMultiplier;

        currentVelocity = Vector3.MoveTowards(currentVelocity, desiredVelocity,
                                              acceleration * Time.deltaTime);

        Vector3 newPosition = transform.position + currentVelocity * Time.deltaTime;
        ApplyMovementLimits(ref newPosition);
        transform.position = newPosition;

        UpdateAnimator(currentVelocity, swimmingBoolParameter != null ? currentVelocity.magnitude : 0f, sprinting);
    }

    private void UpdateAnimator(Vector3 velocity, float maxSpeed, bool sprinting)
    {
        if (animator == null) return;

        float normalizedSpeed = maxSpeed > 0.01f ? velocity.magnitude / maxSpeed : 0f;

        if (speedParamHash != 0)
            animator.SetFloat(speedParamHash, normalizedSpeed, 0.1f, Time.deltaTime);

        if (swimmingBoolHash != 0)
            animator.SetBool(swimmingBoolHash, normalizedSpeed > 0.05f);

        animator.speed = sprinting ? defaultAnimatorSpeed * sprintMultiplier : defaultAnimatorSpeed;
    }

    private void ApplyMovementLimits(ref Vector3 position)
    {
        if (terrainLimit != null)
        {
            Vector3 terrainOrigin = terrainLimit.transform.position;
            float terrainHeight = terrainLimit.SampleHeight(position) + terrainOrigin.y;

            float clearance = Mathf.Max(terrainClearance, 0f);

            if (position.y < terrainHeight + clearance)
                position.y = terrainHeight + clearance;
        }

        if (clampToWorldHeight && position.y > maxWorldHeight)
            position.y = maxWorldHeight;
    }
}
