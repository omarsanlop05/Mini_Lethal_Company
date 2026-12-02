using UnityEngine;
using UnityEngine.AI;

public class EyelessDogBrain : MonoBehaviour
{
    [Header("Configuración de Oído")]
    public float hearingMultiplier = 1f;
    [Tooltip("Distancia máxima a la que un segundo ruido detona el ataque estando en Alerta")]
    public float attackTriggerDistance = 12f;

    [Header("Velocidades")]
    public float patrolSpeed = 2f;
    public float alertSpeed = 4.5f;
    public float lungeSpeed = 14f;

    [Header("Tiempos y Combate")]
    public float alertWaitTime = 4f;
    public float roarDuration = 0.8f;
    public float contactRange = 1.5f;
    public float maxVerticalReach = 1.2f;
    public float damage = 100f;

    [Header("Audio / Extras")]
    public AudioSource roarAudio;

    // Variables de estado compartidas
    [HideInInspector] public bool hasUnprocessedNoise;
    [HideInInspector] public Vector3 lastNoisePos;
    [HideInInspector] public Transform[] waypoints;

    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttackTime;

    void OnEnable() => NoiseSystem.OnNoise += OnNoiseHeard;
    void OnDisable() => NoiseSystem.OnNoise -= OnNoiseHeard;

    void Start()
    {
        var controller = GetComponent<EnemyStateController>();
        if (controller != null)
        {
            waypoints = controller.waypoints;
            player = controller.player;
        }
        if (player != null) playerHealth = player.GetComponentInParent<PlayerHealth>();
    }

    private void OnNoiseHeard(Vector3 pos, float loudness)
    {
        float dist = Vector3.Distance(Flat(transform.position), Flat(pos));
        if (dist > loudness * hearingMultiplier) return;

        lastNoisePos = pos;
        hasUnprocessedNoise = true;
    }

    public bool ConsumeNoise(out Vector3 pos)
    {
        pos = lastNoisePos;
        if (!hasUnprocessedNoise) return false;
        hasUnprocessedNoise = false;
        return true;
    }

    public void CheckContactDamage()
    {
        if (player == null || Time.time < nextAttackTime) return;

        Vector3 diff = player.position - transform.position;
        if (Flat(diff).magnitude <= contactRange && Mathf.Abs(diff.y) <= maxVerticalReach)
        {
            nextAttackTime = Time.time + 1f;
            if (playerHealth != null) playerHealth.TakeDamage(damage);
        }
    }

    public static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
}