using UnityEngine;
using UnityEngine.AI;

public class BrackenStalkState : State
{
    private float stareTimer = 0f;
    private float glanceMin = 0.3f;        // mirada directa mínima -> huye (Retreat)
    private float ambushDistance = 5f;     // si NO lo ves y está a menos de esto (con LOS) -> te ataca por la espalda
    private float lostTimer = 0f;
    private float lostLimit = 0.1f;          // segundos sin verte NI que te mire -> patrol

    public BrackenStalkState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 0.5f;
        stareTimer = 0f;
        lostTimer = 0f;
        animator.SetTrigger("isWalking");
        base.Enter();
    }

    public override void Update()
    {
        bool playerLooking = EnemyPerception.IsPlayerLookingAt(player, npc.transform);
        bool hasLOS = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

        if (playerLooking)
        {
            stareTimer += Time.deltaTime;
            lostTimer = 0f;

            if (stareTimer > glanceMin)
            {
                nextState = new BrackenRetreatState(npc, agent, animator, player, stareTimer);
                stage = EVENT.EXIT;
                return;
            }
        }
        else
        {
            stareTimer = 0f;

            if (hasLOS) lostTimer = 0f;
            else        lostTimer += Time.deltaTime;

            if (lostTimer >= lostLimit)
            {
                nextState = new BrackenPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }

            if (hasLOS && Vector3.Distance(npc.transform.position, player.position) < ambushDistance)
            {
                nextState = new BrackenChaseState(npc, agent, animator, player);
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
