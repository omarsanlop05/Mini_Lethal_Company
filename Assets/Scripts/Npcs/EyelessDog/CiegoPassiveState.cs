using UnityEngine;
using UnityEngine.AI;

/// <summary>Pasivo: deambula sin rumbo fijo (waypoints al azar + desvío aleatorio, con pausas).</summary>
public class CiegoPassiveState : State
{
    readonly CiegoAI ai;
    bool waiting;
    float waitTimer;
    float waitDuration;

    public CiegoPassiveState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PATROL;
        ai = npc.GetComponent<CiegoAI>();
    }

    public override void Enter()
    {
        ai.SetColor(Color.gray);
        agent.isStopped = false;
        agent.speed = ai.wanderSpeed;
        waiting = false;
        agent.SetDestination(ai.RandomWanderPoint());
        ai.Trigger("isWalking");
        base.Enter();
    }

    public override void Update()
    {
        ai.TryContactAttack();   // es ciego, pero si tropieza contigo, te golpea

        if (waiting)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitDuration)
            {
                waiting = false;
                agent.isStopped = false;
                agent.SetDestination(ai.RandomWanderPoint());
            }
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.6f)
        {
            waiting = true;
            waitTimer = 0f;
            waitDuration = Random.Range(ai.waitMin, ai.waitMax);
            agent.isStopped = true;
        }
    }
}
