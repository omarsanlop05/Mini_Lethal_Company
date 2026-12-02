using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Depredador Ciego / Rastreador Acústico.
/// - NO tiene visión: solo reacciona a ruidos (NoiseSystem).
/// - Pasivo: deambula erráticamente por los waypoints de su zona.
/// - Alerta: ruido moderado -> va a la fuente a investigar.
/// - Hostil: ruido fuerte o cercano -> ruge y embiste en línea recta al origen del sonido;
///           luego hace una segunda carga en el área circundante y vuelve a Pasivo.
/// - No salta ni trepa: el NavMesh no conecta con las plataformas elevadas, y además
///   no puede golpear a quien está más alto que Max Vertical Reach.
/// - Mata al contacto (daño letal configurable).
/// Se apoya en tu State.cs y en PlayerHealth.cs.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class CiegoAI : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Vacío = objeto con tag 'Player'")]
    public Transform player;
    [Tooltip("Vacío = se busca 'Waypoints_DepredadorCiego'")]
    public Transform waypointsParent;
    public Animator animator;          // opcional
    public AudioSource roarAudio;      // opcional

    [Header("Oído")]
    [Tooltip("Un ruido con loudness >= esto siempre lo vuelve hostil")]
    public float hostileLoudness = 18f;
    [Tooltip("Cualquier ruido audible a menos de esta distancia lo vuelve hostil")]
    public float hostileDistance = 6f;
    [Tooltip("1 = normal. Súbelo para un oído más fino")]
    public float hearingMultiplier = 1f;

    [Header("Pasivo")]
    public float wanderSpeed = 1.8f;
    [Tooltip("Desvío aleatorio alrededor de cada waypoint (m)")]
    public float wanderJitter = 3f;
    public float waitMin = 1f;
    public float waitMax = 3f;

    [Header("Alerta")]
    public float investigateSpeed = 4.5f;
    public float scanTime = 3f;
    public float scanTurnSpeed = 80f;

    [Header("Hostil")]
    public float roarTime = 0.9f;
    public float chargeSpeed = 14f;
    [Tooltip("Metros extra que se pasa del punto objetivo")]
    public float chargeOvershoot = 1.5f;
    public float pauseBetweenCharges = 0.5f;
    public float secondChargeRadius = 8f;
    public float minSecondChargeDistance = 3f;
    [Tooltip("Tras terminar, tiempo que ignora ruidos")]
    public float cooldownAfterHostile = 1.5f;

    [Header("Ataque por contacto")]
    public float contactRange = 1.5f;
    [Tooltip("Si el jugador está más alto que esto, no lo alcanza (refugios elevados)")]
    public float maxVerticalReach = 1.2f;
    public float contactDamage = 100f;
    public float attackCooldown = 0.8f;

    [Header("Debug")]
    [Tooltip("Gris = pasivo, amarillo = alerta, rojo = hostil")]
    public bool debugColors = true;

    // ───── Datos compartidos con los estados ─────
    [HideInInspector] public Vector3 noiseTarget;
    [HideInInspector] public int noiseVersion;
    [HideInInspector] public float ignoreNoiseUntil;
    [HideInInspector] public Transform[] waypoints = new Transform[0];

    NavMeshAgent agent;
    State current;
    PlayerHealth playerHealth;
    Renderer rend;
    float nextAttackTime;
    Vector3 homePos;
    int lastWanderIndex = -1;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponentInChildren<Renderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (waypointsParent == null)
        {
            var w = GameObject.Find("Waypoints_DepredadorCiego");
            if (w != null) waypointsParent = w.transform;
        }

        if (waypointsParent != null)
        {
            waypoints = new Transform[waypointsParent.childCount];
            for (int i = 0; i < waypoints.Length; i++) waypoints[i] = waypointsParent.GetChild(i);
        }
        else
        {
            Debug.LogWarning("CiegoAI: sin waypoints, deambulará alrededor de su punto inicial.", this);
        }

        if (player != null) playerHealth = player.GetComponentInParent<PlayerHealth>();
    }

    void OnEnable() { NoiseSystem.OnNoise += Hear; }
    void OnDisable() { NoiseSystem.OnNoise -= Hear; }

    void Start()
    {
        if (!agent.isOnNavMesh)
            Debug.LogError("CiegoAI: el agente NO está sobre un NavMesh. Colócalo dentro de su zona y revisa Base Offset.", this);

        homePos = transform.position;
        current = new CiegoPassiveState(gameObject, agent, animator, player);
    }

    void Update()
    {
        if (current == null) return;
        State next = current.Process();
        if (next != null) current = next;
    }

    // ───────────── Oído ─────────────

    void Hear(Vector3 pos, float loudness)
    {
        if (current == null || Time.time < ignoreNoiseUntil) return;
        if (current is CiegoHostileState) return;   // ya está en plena embestida

        float dist = Vector3.Distance(Flat(transform.position), Flat(pos));
        if (dist > loudness * hearingMultiplier) return;   // no llega hasta él

        noiseTarget = pos;
        noiseVersion++;

        bool hostile = loudness >= hostileLoudness || dist <= hostileDistance;
        if (hostile)
            current = new CiegoHostileState(gameObject, agent, animator, player);
        else if (current is CiegoPassiveState)
            current = new CiegoAlertState(gameObject, agent, animator, player);
        // si ya está en Alert, el estado detecta el cambio de noiseVersion y redirige
    }

    // ───────────── Utilidades ─────────────

    public static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    public Vector3 RandomWanderPoint()
    {
        Vector3 basePos;
        if (waypoints.Length > 0)
        {
            int idx = Random.Range(0, waypoints.Length);
            if (waypoints.Length > 1 && idx == lastWanderIndex) idx = (idx + 1) % waypoints.Length;
            lastWanderIndex = idx;
            basePos = waypoints[idx].position;
        }
        else
        {
            basePos = homePos + new Vector3(Random.Range(-15f, 15f), 0f, Random.Range(-15f, 15f));
        }

        Vector2 j = Random.insideUnitCircle * wanderJitter;
        Vector3 cand = basePos + new Vector3(j.x, 0f, j.y);
        return NavMesh.SamplePosition(cand, out NavMeshHit hit, 4f, NavMesh.AllAreas) ? hit.position : basePos;
    }

    /// <summary>Si toca al jugador (y no está demasiado alto), lo golpea.</summary>
    public void TryContactAttack()
    {
        if (player == null || Time.time < nextAttackTime) return;

        Vector3 d = player.position - transform.position;
        if (Flat(d).magnitude > contactRange || Mathf.Abs(d.y) > maxVerticalReach) return;

        nextAttackTime = Time.time + attackCooldown;
        if (playerHealth != null) playerHealth.TakeDamage(contactDamage);
        else Debug.Log("Ciego: golpe al jugador (" + contactDamage + "), pero no hay PlayerHealth.");
    }

    public void SetColor(Color c)
    {
        if (debugColors && rend != null) rend.material.color = c;
    }

    public void PlayRoar() { if (roarAudio != null) roarAudio.Play(); }

    public void Trigger(string triggerName)
    {
        if (animator != null) animator.SetTrigger(triggerName);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hostileDistance);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, contactRange);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(noiseTarget, 0.6f);
        }
    }
}
