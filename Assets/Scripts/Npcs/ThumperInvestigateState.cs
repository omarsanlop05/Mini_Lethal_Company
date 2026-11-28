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
        if (EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle")))
        {
            nextState = new ThumperChaseState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (timer >= investigateTime)
        {
            // Vuelve a patrullar (puedes reutilizar tu Patrol existente o crear uno simple)
            nextState = new Patrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}