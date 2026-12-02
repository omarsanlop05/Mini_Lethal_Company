using UnityEngine;
using UnityEngine.AI;

public class NutcrackerPatrolState : State
{
    private float patrolTimer = 0f;

    public NutcrackerPatrolState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 2.5f;
        base.Enter();
    }

    public override void Update()
    {
        patrolTimer += Time.deltaTime;
        if (patrolTimer > 4f || agent.remainingDistance < 0.5f)
        {
            patrolTimer = 0f;
            Vector3 wander = npc.transform.position + Random.insideUnitSphere * 8f;
            wander.y = npc.transform.position.y;
            agent.SetDestination(wander);
        }

        // Detección de movimiento
        Drive drive = player.GetComponent<Drive>();
        bool playerMoving = drive != null && Mathf.Abs(drive.currentSpeed) > 0.1f;
        bool visible = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"))
                       && Vector3.Distance(npc.transform.position, player.position) < 15f;

        if (playerMoving && visible)
        {
            nextState = new NutcrackerAimState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}