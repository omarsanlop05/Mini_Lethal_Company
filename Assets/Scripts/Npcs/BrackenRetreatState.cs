using UnityEngine;
using UnityEngine.AI;

public class BrackenRetreatState : State
{
    private float stareTimer;
    private float stareLimit = 2f;
    private float calmTimer = 0f;
    private float calmTime = 2f;         // segundos sin que lo mires antes de volver a Stalk
    private float minRetreatTime = 1.5f; // tiempo mínimo huyendo antes de poder volver a Stalk
    private float retreatTimer = 0f;

    public BrackenRetreatState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player, float _stareTime = 0f)
        : base(_npc, _agent, _anim, _player)
    {
        stareTimer = _stareTime;
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 4.5f;      // un poco más lento (huida visible)
        calmTimer = 0f;
        retreatTimer = 0f;

        Vector3 fleeDir = (npc.transform.position - player.position).normalized;
        Vector3 target = npc.transform.position + fleeDir * 12f;  // 12 m, no 8
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 6f, NavMesh.AllAreas))
            target = hit.position;
        agent.SetDestination(target);

        base.Enter();
    }

    public override void Update()
    {
        retreatTimer += Time.deltaTime;
        bool playerLooking = EnemyPerception.IsPlayerLookingAt(player, npc.transform);

        if (playerLooking)
        {
            calmTimer = 0f;
            stareTimer += Time.deltaTime;

            if (stareTimer >= stareLimit)
            {
                nextState = new BrackenChaseState(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
            return;
        }

        stareTimer = 0f;
        calmTimer += Time.deltaTime;

        if (calmTimer >= calmTime && retreatTimer >= minRetreatTime)
        {
            nextState = new BrackenStalkState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }
}