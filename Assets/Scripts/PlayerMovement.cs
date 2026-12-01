using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour {
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Detección de Suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

    private Vector2 moveInput;
    private Transform mainCameraTransform;
    private bool canMove = true;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();

        if (Camera.main != null) {
            mainCameraTransform = Camera.main.transform;
        }

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start() {
        // NOTA: Eliminamos el bloqueo del cursor en Start() para dar control al MainMenuManager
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
    }

    private void FixedUpdate() {
        if (!canMove) return;
        MoveAndRotatePlayer();
    }

    private void MoveAndRotatePlayer() {
        if (mainCameraTransform == null) return;

        Vector3 camForward = mainCameraTransform.forward;
        Vector3 camRight = mainCameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = camForward * moveInput.y + camRight * moveInput.x;

        // Aumentamos el umbral a 0.1f para ignorar ruidos de cámara o micro-inputs
        if (moveInput.sqrMagnitude > 0.1f && moveDirection.sqrMagnitude > 0.1f) {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }

        Vector3 targetVelocity = moveDirection * moveSpeed;

        rb.linearVelocity = new Vector3(
            targetVelocity.x,
            rb.linearVelocity.y,
            targetVelocity.z
        );
    }

    private void OnJumpPerformed(InputAction.CallbackContext context) {
        Debug.Log($"Intento de Salto -> canMove: {canMove} | IsGrounded: {IsGrounded()}");
        if (canMove && IsGrounded()) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private bool IsGrounded() {
        if (groundCheck != null) {
            return Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
        }
        return false;
    }

    private void OnCollisionEnter(Collision collision) {

    }

    private void OnCollisionExit(Collision collision) {

    }

    private void OnDrawGizmosSelected() {
        if (groundCheck != null) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }

    // Métodos para controlar el estado del Cursor e Inputs desde la UI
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