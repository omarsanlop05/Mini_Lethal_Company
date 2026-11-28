using UnityEngine;
using UnityEngine.AI;

public class EyelessDogPatrolState : State
{
    private float wanderTimer = 0f;
    private float nextWander = 3f;

    public EyelessDogPatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 2f;
        base.Enter();
    }

    public override void Update()
    {
        // Escucha: si el jugador hace ruido, pasa a persecución
        if (EnemyPerception.PlayerNoiseLevel(player, 2f) > 0f)
        {
            nextState = new EyelessDogChaseState(npc, agent, animator, player);
            stage = EVENT.EXIT;
            return;
        }

        // Merodeo simple
        wanderTimer += Time.deltaTime;
        if (wanderTimer >= nextWander || agent.remainingDistance < 0.5f)
        {
            wanderTimer = 0f;
            Vector3 randomPoint = npc.transform.position + Random.insideUnitSphere * 6f;
            randomPoint.y = npc.transform.position.y;
            agent.SetDestination(randomPoint);
        }
    }
}