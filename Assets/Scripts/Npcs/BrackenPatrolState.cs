using UnityEngine;
using UnityEngine.AI;

// Patrol compartido (wander libre, sin checkpoints).
// Al ver al jugador (LOS + distancia):
//   Bracken   -> Stalk (≤ 10 m)
//   Thumper   -> Chase (≤ 20 m)
//   Coil-Head -> Chase (≤ CoilHeadChaseState.SightRadius)
public class BrackenPatrolState : State
{
    private float wanderTimer = 0f;
    private float nextWander = 4f;
    private float detectRadius;
    private EnemyStateController.EnemyType type;

    public BrackenPatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PATROL;

        var controller = npc.GetComponent<EnemyStateController>();
        type = controller != null ? controller.enemyType : EnemyStateController.EnemyType.Bracken;

        switch (type)
        {
            case EnemyStateController.EnemyType.Thumper:  detectRadius = 20f; break;
            case EnemyStateController.EnemyType.CoilHead: detectRadius = CoilHeadChaseState.SightRadius; break;
            default:                                      detectRadius = 10f; break;
        }
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 2f;
        animator.SetTrigger("isWalking");
        base.Enter();
    }

    public override void Update()
    {
        // LOS + distancia máxima (sin cono de visión)
        bool seesPlayer = Vector3.Distance(npc.transform.position, player.position) < detectRadius
                       && EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (seesPlayer)
        {
            switch (type)
            {
                case EnemyStateController.EnemyType.Thumper:
                    nextState = new ThumperChaseState(npc, agent, animator, player);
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

        // Wander aleatorio
        wanderTimer += Time.deltaTime;
        if (wanderTimer >= nextWander || agent.remainingDistance < 0.5f)
        {
            wanderTimer = 0f;
            Vector3 wander = npc.transform.position + Random.insideUnitSphere * 8f;
            wander.y = npc.transform.position.y;
            agent.SetDestination(wander);
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }
}
