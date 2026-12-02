using UnityEngine;
using UnityEngine.AI;

public class BrackenPatrolState : State
{
    private Transform[] waypoints;
    private int currentWaypointIndex = -1;
    private bool randomOrder = true; // true = ruta impredecible (ideal para Bracken), false = secuencial

    private float wanderTimer = 0f;
    private float nextWander = 4f;
    private float detectRadius;
    private EnemyStateController.EnemyType type;

    public BrackenPatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player, Transform[] _waypoints = null)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PATROL;

        var controller = npc.GetComponent<EnemyStateController>();
        type = controller != null ? controller.enemyType : EnemyStateController.EnemyType.Bracken;

        waypoints = (_waypoints != null && _waypoints.Length > 0)
        ? _waypoints
        : (controller != null ? controller.waypoints : null);

        switch (type)
        {
            case EnemyStateController.EnemyType.Thumper:  detectRadius = 20f; break;
            case EnemyStateController.EnemyType.CoilHead: detectRadius = CoilHeadChaseState.SightRadius; break;
            default:                                      detectRadius = 25f; break;
        }
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 2f;
        animator.SetTrigger("isWalking");

        // Si tiene waypoints asignados, elige el más cercano para empezar a patrullar
        if (HasWaypoints())
        {
            currentWaypointIndex = GetClosestWaypointIndex();
            agent.SetDestination(waypoints[currentWaypointIndex].position);
        }

        base.Enter();
    }

    public override void Update()
    {
        // 1. Detección del jugador
        bool seesPlayer = Vector3.Distance(npc.transform.position, player.position) < detectRadius
                       && EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (seesPlayer)
        {
            switch (type)
            {
                case EnemyStateController.EnemyType.Thumper:
                    nextState = new ThumperAlertState(npc, agent, animator, player);
                    break;
                case EnemyStateController.EnemyType.CoilHead:
                    nextState = new CoilHeadChaseState(npc, agent, animator, player);
                    break;
                default:
                    nextState = new BrackenStalkState(npc, agent, animator, player);
                    break;
            }

            stage = EVENT.EXIT;
            return;
        }

        // 2. Navegación por Waypoints
        if (HasWaypoints())
        {
            // Verifica que ya haya calculado la ruta y esté cerca del punto destino
            if (!agent.pathPending && agent.remainingDistance <= 0.6f)
            {
                SelectNextWaypoint();
                agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
        else
        {
            // Fallback: wander libre si no se asignaron waypoints
            wanderTimer += Time.deltaTime;
            if (wanderTimer >= nextWander || agent.remainingDistance < 0.5f)
            {
                wanderTimer = 0f;
                Vector3 wander = npc.transform.position + Random.insideUnitSphere * 8f;
                wander.y = npc.transform.position.y;
                agent.SetDestination(wander);
            }
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }

    private bool HasWaypoints()
    {
        return waypoints != null && waypoints.Length > 0;
    }

    private int GetClosestWaypointIndex()
    {
        int closest = 0;
        float minDist = Mathf.Infinity;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            float dist = Vector3.Distance(npc.transform.position, waypoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = i;
            }
        }
        return closest;
    }

    private void SelectNextWaypoint()
    {
        if (waypoints.Length == 1)
        {
            currentWaypointIndex = 0;
            return;
        }

        if (randomOrder)
        {
            // Elige un waypoint distinto al actual
            int next = currentWaypointIndex;
            while (next == currentWaypointIndex)
            {
                next = Random.Range(0, waypoints.Length);
            }
            currentWaypointIndex = next;
        }
        else
        {
            // Recorrido en ciclo (0, 1, 2... y vuelve a 0)
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}