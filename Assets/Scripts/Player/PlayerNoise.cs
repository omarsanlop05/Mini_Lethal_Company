using UnityEngine;

/// <summary>
/// Hace que el jugador emita ruido de pasos según su velocidad REAL (mide el desplazamiento,
/// así funciona con cualquier controlador: Drive, CharacterController, Rigidbody...).
///   - Agachado        -> silencio absoluto
///   - Caminando       -> ruido bajo (solo se oye de muy cerca)
///   - Corriendo       -> ruido medio (se oye de lejos)
/// </summary>
public class PlayerNoise : MonoBehaviour
{
    [Header("Agachado")]
    [Tooltip("Tu controlador real puede asignar esto directamente (y desmarcar Use Crouch Key)")]
    public bool crouching;
    public bool useCrouchKey = true;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Velocidades (m/s)")]
    public float walkMinSpeed = 0.5f;
    public float runMinSpeed = 4f;

    [Header("Ruido = radio en metros")]
    public float walkLoudness = 5f;
    public float runLoudness = 14f;
    public float crouchLoudness = 0f;

    [Header("Cadencia de pasos (s)")]
    public float walkStepInterval = 0.55f;
    public float runStepInterval = 0.32f;

    public bool logNoise = false;

    Vector3 lastPos;
    float stepTimer;

    void Start() { lastPos = transform.position; }

    void Update()
    {
        if (useCrouchKey) crouching = Input.GetKey(crouchKey);

        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        Vector3 delta = transform.position - lastPos;
        delta.y = 0f;
        lastPos = transform.position;
        float speed = delta.magnitude / dt;

        if (speed < walkMinSpeed) { stepTimer = 0f; return; }

        bool running = speed >= runMinSpeed && !crouching;
        float loudness = crouching ? crouchLoudness : (running ? runLoudness : walkLoudness);
        float interval = running ? runStepInterval : walkStepInterval;

        stepTimer -= dt;
        if (stepTimer > 0f) return;
        stepTimer = interval;

        if (loudness > 0f)
        {
            NoiseSystem.Emit(transform.position, loudness);
            if (logNoise) Debug.Log("Paso " + (running ? "corriendo" : "caminando") + " (radio " + loudness + " m)");
        }
    }
}
