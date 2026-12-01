using UnityEngine;
using UnityEngine.AI;

public class BrackenStalkState : State
{
    private float stareTimer = 0f;
    private float glanceMin = 0.3f;   // mirada mínima para que cuente como "te vi" -> Retreat
    private float stareLimit = 2f;    // mirada sostenida -> Chase
    private float lostTimer = 0f;
    private float lostLimit = 6f;     // segundos sin verte NI que te mire -> patrol

    public BrackenStalkState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 3.5f;
        stareTimer = 0f;
        lostTimer = 0f;
        animator.SetTrigger("isWalking");
        base.Enter();
    }

    public override void Update()
    {
        // IsPlayerLookingAt ya descarta miradas con obstáculo en medio
        bool playerLooking = EnemyPerception.IsPlayerLookingAt(player, npc.transform);
        bool hasLOS = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (playerLooking)
        {
            stareTimer += Time.deltaTime;
            lostTimer = 0f;   // te está mirando → no se rinde

            // Mirada sostenida ≥ 2 s seguidos → se enoja
            if (stareTimer >= stareLimit)
            {
                nextState = new BrackenChaseState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
        }
        else
        {
            // Dejó de mirar: si fue una mirada corta (> 0.3 s y < 2 s) → retrocede
            if (stareTimer > glanceMin)
            {
                nextState = new BrackenRetreatState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }

            stareTimer = 0f;

            // Solo se rinde si pasan 6 s sin LOS y sin mirada
            if (hasLOS) lostTimer = 0f;
            else        lostTimer += Time.deltaTime;

            if (lostTimer >= lostLimit)
            {
                nextState = new BrackenPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }

            Vector3 behindPlayer = player.position - player.forward * 2f;
            agent.SetDestination(behindPlayer);
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }
}
