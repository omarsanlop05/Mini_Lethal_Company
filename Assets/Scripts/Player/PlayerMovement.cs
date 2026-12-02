using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour {
    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 4.5f;
    [SerializeField] private float sprintSpeed = 8.5f;
    [SerializeField] private float crouchSpeed = 2.2f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Agacharse (Sigilo)")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchHeight = 1.1f;

    [Header("Detección de Suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private PlayerInput playerInput;
    private PlayerNoise playerNoise;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;

    private Vector2 moveInput;
    private Transform mainCameraTransform;
    private bool canMove = true;
    private bool isCrouching = false;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        playerInput = GetComponent<PlayerInput>();
        playerNoise = GetComponent<PlayerNoise>();

        if (Camera.main != null) {
            mainCameraTransform = Camera.main.transform;
        }

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        sprintAction = playerInput.actions["Sprint"];
        crouchAction = playerInput.actions["Crouch"];

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (capsuleCollider != null) {
            standingHeight = capsuleCollider.height;
        }
    }

    private void OnEnable() {
        jumpAction.performed += OnJumpPerformed;
    }

    private void OnDisable() {
        jumpAction.performed -= OnJumpPerformed;
    }

    private void Update() {
        if (!canMove) return;

        moveInput = moveAction.ReadValue<Vector2>();
        HandleCrouch();
    }

    private void FixedUpdate() {
        if (!canMove) return;
        MoveAndRotatePlayer();
    }

    private void HandleCrouch() {
        if (crouchAction == null) return;

        // Mantener pulsado para agacharse
        bool wantsToCrouch = crouchAction.IsPressed();

        if (wantsToCrouch != isCrouching) {
            isCrouching = wantsToCrouch;

            // Ajusta la altura física del jugador si tiene CapsuleCollider
            if (capsuleCollider != null) {
                capsuleCollider.height = isCrouching ? crouchHeight : standingHeight;
                capsuleCollider.center = new Vector3(0f, capsuleCollider.height * 0.5f, 0f);
            }

            // Sincroniza directamente con PlayerNoise (silencio absoluto)
            if (playerNoise != null) {
                playerNoise.crouching = isCrouching;
            }
        }
    }

    private void MoveAndRotatePlayer() {
        if (mainCameraTransform == null) return;

        // 1. Rotar el cuerpo hacia donde mira la cámara
        Vector3 lookForward = mainCameraTransform.forward;
        lookForward.y = 0f;
        if (lookForward.sqrMagnitude > 0.001f) {
            rb.MoveRotation(Quaternion.LookRotation(lookForward));
        }

        // 2. Filtrar drift del control
        Vector2 cleanInput = moveInput.magnitude < 0.15f ? Vector2.zero : moveInput;
        Vector3 moveDirection = (transform.forward * cleanInput.y + transform.right * cleanInput.x).normalized;

        // 3. Evitar empujar contra paredes
        if (moveDirection.sqrMagnitude > 0.01f) {
            if (rb.SweepTest(moveDirection, out RaycastHit hit, 0.15f, QueryTriggerInteraction.Ignore)) {
                moveDirection = Vector3.ProjectOnPlane(moveDirection, hit.normal).normalized;
            }
        }

        // 4. Elegir velocidad según estado (Agachado > Corriendo > Caminando)
        float currentSpeed = walkSpeed;
        if (isCrouching) {
            currentSpeed = crouchSpeed;
        } else if (sprintAction != null && sprintAction.IsPressed()) {
            currentSpeed = sprintSpeed;
        }

        Vector3 targetVelocity = moveDirection * currentSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }

    private void OnJumpPerformed(InputAction.CallbackContext context) {
        if (canMove && IsGrounded() && !isCrouching) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            NoiseSystem.Emit(transform.position, 12f);
        }
    }

    private bool IsGrounded() {
        if (groundCheck != null) {
            return Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
        }
        return false;
    }

    public void DisableControl() {
        canMove = false;
        moveInput = Vector2.zero;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void EnableControl() {
        canMove = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}