using UnityEngine;
using UnityEngine.AI;

public class EnemyStateController : MonoBehaviour
{
    public enum EnemyType { Bracken, CoilHead, EyelessDog, Nutcracker, Thumper }

    [Header("Tipo de enemigo")]
    public EnemyType enemyType = EnemyType.Bracken;

    [Header("Referencias")]
    public Transform player;
    public string playerTag = "Player";
    public Transform[] waypoints;

    private NavMeshAgent agent;
    private Animator animator;
    private State currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (agent == null)    { Debug.LogError($"[{name}] ❌ Falta NavMeshAgent"); enabled = false; return; }
        if (animator == null) { Debug.LogError($"[{name}] ❌ Falta Animator");    enabled = false; return; }

        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag(playerTag);
            if (p != null) player = p.transform;
        }
        if (player == null)
        {
            Debug.LogError($"[{name}] ❌ No hay player asignado ni tag '{playerTag}'");
            enabled = false;
            return;
        }

        Debug.Log($"[{name}] Creando estado para enemyType='{enemyType}'");

        currentState = CreateInitialState();

        if (currentState == null)
        {
            Debug.LogError($"[{name}] ❌ CreateInitialState devolvió null. " +
                           $"Enum='{enemyType}'. ¿Falta el archivo del estado " +
                           $"o el case no existe?");
            enabled = false;
            return;
        }

        Debug.Log($"[{name}] ✅ Estado creado: {currentState.GetType().Name} | " +
                  $"OnNavMesh: {agent.isOnNavMesh} | isStopped: {agent.isStopped} | speed: {agent.speed}");

        //currentState.Enter();
    }

    void Update()
    {
        if (currentState == null) return;
        currentState = currentState.Process();
    }

    private State CreateInitialState()
    {
        Debug.Log($"[{name}] → Evaluando case para '{enemyType}'");

        switch (enemyType)
        {
            case EnemyType.Bracken:
                Debug.Log($"[{name}] → instanciando BrackenPatrolState");
                return new BrackenPatrolState(gameObject, agent, animator, player, waypoints);

            case EnemyType.CoilHead:
                Debug.Log($"[{name}] → instanciando BrackenPatrolState (CoilHead)");
                return new BrackenPatrolState(gameObject, agent, animator, player, waypoints);

            //case EnemyType.EyelessDog:
                //Debug.Log($"[{name}] → instanciando EyelessDogPatrolState");
                //return new EyelessDogPatrolState(gameObject, agent, animator, player);

            case EnemyType.Nutcracker:
                Debug.Log($"[{name}] → instanciando NutcrackerPatrolState");
                return new NutcrackerPatrolState(gameObject, agent, animator, player);

            case EnemyType.Thumper:
                Debug.Log($"[{name}] → instanciando BrackenPatrolState (Thumper)");
                return new BrackenPatrolState(gameObject, agent, animator, player, waypoints);

            default:
                Debug.LogError($"[{name}] → ❌ ¡Default alcanzado! enum={enemyType}");
                return new Idle(gameObject, agent, animator, player);
        }
    }
}
