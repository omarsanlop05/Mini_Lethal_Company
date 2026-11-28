

using UnityEngine;
using UnityEngine.AI;

public class CoilHeadChaseState : State
{
    private float chaseTimer = 0f;
    private float maxChaseTime = 35f;

    public CoilHeadChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 8f;
        chaseTimer = 0f;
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
            agent.SetDestination(player.position);

            // Si está muy cerca, daño (aunque en el juego no "ataca" directamente, sí empuja/daña)
            if (Vector3.Distance(npc.transform.position, player.position) < 1f)
            {
                Debug.Log("Coil-Head te alcanzó.");
            }
        }
    }
}