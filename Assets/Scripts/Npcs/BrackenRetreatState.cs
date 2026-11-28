using UnityEngine;
using UnityEngine.AI;

public class BrackenRetreatState : State
{
    public BrackenRetreatState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 6f;
        // Huye en dirección opuesta al jugador
        Vector3 fleeDir = (npc.transform.position - player.position).normalized;
        agent.SetDestination(npc.transform.position + fleeDir * 8f);
        base.Enter();
    }

    public override void Update()
    {
        if (agent.remainingDistance < 1f || !EnemyPerception.IsPlayerLookingAt(player, npc.transform))
        {
            nextState = new BrackenStalkState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}