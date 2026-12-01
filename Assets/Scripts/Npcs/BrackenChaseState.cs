using UnityEngine;
using UnityEngine.AI;

public class BrackenChaseState : State
{
    private float lostTimer = 0f;
    private float lostGrace = 2f;   // segundos sin verte antes de rendirse
    private Vector3 lastSeenPosition;

    public BrackenChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.ATTACK;
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 7f;
        lostTimer = 0f;
        lastSeenPosition = player.position;
        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        if (Vector3.Distance(npc.transform.position, player.position) < 1.5f)
        {
            //player.GetComponent<PlayerHealth>()?.TakeDamage("Bracken"); // todo later
            return;
        }

        // Solo LOS (sin cono de 30°): si te ve, sigue persiguiendo aunque estés de lado
        bool stillVisible = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (stillVisible)
        {
            lostTimer = 0f;
            lastSeenPosition = player.position;
            agent.SetDestination(player.position);
        }
        else
        {
            lostTimer += Time.deltaTime;

            // Sigue yendo a la última posición donde te vio mientras corre el grace
            agent.SetDestination(lastSeenPosition);

            if (lostTimer >= lostGrace)
            {
                // Se rinde → patrulla
                nextState = new BrackenPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isRunning");
        base.Exit();
    }
}
