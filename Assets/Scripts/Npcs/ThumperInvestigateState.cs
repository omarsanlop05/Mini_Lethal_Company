using UnityEngine;
using UnityEngine.AI;

public class ThumperInvestigateState : State
{
    private float investigateTime = 3f;
    private float timer = 0f;

    public ThumperInvestigateState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = true;
        timer = 0f;
        base.Enter();
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        // Busca de nuevo al jugador
        // LOS + distancia máxima (20 m), igual que en Chase; evita el ping-pong Chase <-> Investigate
        if (EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"))
            && Vector3.Distance(npc.transform.position, player.position) < 20f)
        {
            nextState = new ThumperChaseState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (timer >= investigateTime)
        {
            // Vuelve a patrullar (wander libre; el Patrol del tutorial falla sin checkpoints)
            nextState = new BrackenPatrolState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}