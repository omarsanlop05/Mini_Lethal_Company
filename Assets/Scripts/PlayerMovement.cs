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

        // 1. Rotar el cuerpo del jugador hacia donde mira la cámara (solo eje horizontal Y)
        Vector3 lookForward = mainCameraTransform.forward;
        lookForward.y = 0f;
        if (lookForward.sqrMagnitude > 0.001f) {
            Quaternion targetRotation = Quaternion.LookRotation(lookForward);
            rb.MoveRotation(targetRotation);
        }

        // 2. Filtrar ruido/drift del control (Deadzone de 0.15)
        Vector2 cleanInput = moveInput.magnitude < 0.15f ? Vector2.zero : moveInput;

        // 3. Calcular dirección de movimiento deseada
        Vector3 moveDirection = (transform.forward * cleanInput.y + transform.right * cleanInput.x).normalized;

        // 4. Evitar empujar directamente contra paredes
        if (moveDirection.sqrMagnitude > 0.01f) {
            if (rb.SweepTest(moveDirection, out RaycastHit hit, 0.15f, QueryTriggerInteraction.Ignore)) {
                moveDirection = Vector3.ProjectOnPlane(moveDirection, hit.normal).normalized;
            }
        }

        Vector3 targetVelocity = moveDirection * moveSpeed;

        // Si no hay input, frenar en seco el movimiento horizontal (mantiene la gravedad en Y)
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