using UnityEngine;
using UnityEngine.AI;

public class BrackenRetreatState : State
{
    private float retreatTimer = 0f;
    private float minRetreatTime = 1.5f;   // mínimo huyendo (si no, saldría al instante: entra justo cuando el jugador deja de mirar)

    public BrackenRetreatState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 6f;
        retreatTimer = 0f;
        // Huye en dirección opuesta al jugador
        Vector3 fleeDir = (npc.transform.position - player.position).normalized;
        agent.SetDestination(npc.transform.position + fleeDir * 8f);
        base.Enter();
    }

    public override void Update()
    {
        retreatTimer += Time.deltaTime;

        bool arrived = !agent.pathPending && agent.remainingDistance < 1f;
        bool playerLookedAway = retreatTimer >= minRetreatTime
                             && !EnemyPerception.IsPlayerLookingAt(player, npc.transform);

        if (arrived || playerLookedAway)
        {
            nextState = new BrackenStalkState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}
