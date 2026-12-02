using UnityEngine;
using UnityEngine.AI;

public class CoilHeadChaseState : State
{
    public const float SightRadius = 15f;   // distancia máxima a la que te ve (con LOS)

    private float chaseTimer = 0f;
    private float maxChaseTime = 15f;

    private Vector3 lastSeenPosition;
    private float lostTimer = 0f;
    private float lostGrace = 0.3f;           // segundos sin verte antes de rendirse

    public CoilHeadChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 2f;
        chaseTimer = 0f;
        lostTimer = 0f;
        lastSeenPosition = player.position;
        base.Enter();
    }

    public override void Update()
    {
        chaseTimer += Time.deltaTime;
        if (chaseTimer >= maxChaseTime)
        {
            nextState = new CoilHeadRestState(npc, agent, animator, player);
            stage = EVENT.EXIT;
            return;
        }

        // ¿Te ve? (LOS + distancia máxima)
        bool seesPlayer = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"))
                       && Vector3.Distance(npc.transform.position, player.position) < SightRadius;

        if (seesPlayer)
        {
            lostTimer = 0f;
            lastSeenPosition = player.position;
        }
        else
        {
            lostTimer += Time.deltaTime;
            if (lostTimer >= lostGrace)
            {
                // Te perdió de vista → deja de perseguirte
                nextState = new BrackenPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
        }

        bool looking = EnemyPerception.IsPlayerLookingAt(player, npc.transform, 30f)
                    && EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (looking)
        {
            // Congelado: no se mueve mientras lo miran
            agent.isStopped = true;
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(lastSeenPosition);   // última posición donde te vio

            // Si está muy cerca, daño (aunque en el juego no "ataca" directamente, sí empuja/daña)
            if (Vector3.Distance(npc.transform.position, player.position) < 1f)
            {
                Debug.Log("Coil-Head te alcanzó.");
            }
        }
    }
}
