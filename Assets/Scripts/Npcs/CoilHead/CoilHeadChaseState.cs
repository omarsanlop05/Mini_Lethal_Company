using UnityEngine;
using UnityEngine.AI;

public class CoilHeadChaseState : State
{
    public const float SightRadius = 18f;

    private float chaseSpeed = 11f;
    private float chaseTimer = 0f;
    private float maxChaseTime = 20f;

    private Vector3 lastSeenPosition;
    private bool hasSightOfPlayer;
    private float searchWaitTimer = 0f;
    private float searchWaitDuration = 2.5f;

    private LayerMask obstacleMask;

    public CoilHeadChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PURSUE;
        obstacleMask = LayerMask.GetMask("Obstacle");
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        chaseTimer = 0f;
        searchWaitTimer = 0f;
        lastSeenPosition = player.position;
        hasSightOfPlayer = true;

        animator.speed = 1f;
        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        // 1. Límite de tiempo total de persecución -> entra en descanso
        chaseTimer += Time.deltaTime;
        if (chaseTimer >= maxChaseTime)
        {
            nextState = new CoilHeadRestState(npc, agent, animator, player);
            stage = EVENT.EXIT;
            return;
        }

        // 2. Comprobar si el CoilHead tiene línea de visión directa hacia el jugador
        float distToPlayer = Vector3.Distance(npc.transform.position, player.position);
        hasSightOfPlayer = distToPlayer <= SightRadius
                        && EnemyPerception.HasLineOfSight(npc.transform, player, obstacleMask);

        if (hasSightOfPlayer)
        {
            lastSeenPosition = player.position;
            searchWaitTimer = 0f;
        }

        // 3. Comprobar si el jugador está mirando al CoilHead (ángulo de 45° + sin obstáculos)
        bool playerIsLooking = EnemyPerception.IsPlayerLookingAt(player, npc.transform, 45f);

        if (playerIsLooking)
        {
            // CONGELADO: frena en seco y congela el frame actual de animación
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            animator.speed = 0f;
            return;
        }

        // NO LO MIRAN: reanuda movimiento y animación a máxima velocidad
        agent.isStopped = false;
        animator.speed = 1f;
        agent.SetDestination(lastSeenPosition);

        // 4. Ataque si alcanza al jugador
        if (distToPlayer <= 1.2f)
        {
            var health = player.GetComponentInParent<PlayerHealth>();
            if (health != null) health.TakeDamage(100f);
        }

        // 5. Si perdió de vista al jugador, va rápido a lastSeenPosition y al llegar busca un momento
        if (!hasSightOfPlayer && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.6f)
        {
            searchWaitTimer += Time.deltaTime;
            if (searchWaitTimer >= searchWaitDuration)
            {
                nextState = new EnemyPatrol(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }

    public override void Exit()
    {
        animator.speed = 1f; // Asegura restaurar la velocidad de animación al salir
        animator.ResetTrigger("isRunning");
        base.Exit();
    }
}