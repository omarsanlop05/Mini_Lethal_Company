using UnityEngine;
using UnityEngine.AI;

public class ThumperChaseState : State
{
    private Vector3 lastSeenPosition;
    private float acceleration = 0f;
    private float maxSpeed = 10f;

    public ThumperChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 4f;   // velocidad base 4 u/s
        acceleration = 0f;
        lastSeenPosition = player.position;
        base.Enter();
    }

    public override void Update()
    {
        // Línea de visión (solo visual)
        bool seesPlayer = EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"))
                       && Vector3.Distance(npc.transform.position, player.position) < 20f;

        if (seesPlayer)
        {
            lastSeenPosition = player.position;
            // Acelera solo si va relativamente recto (simula dificultad en curvas)
            float turnAngle = Vector3.Angle(npc.transform.forward, (player.position - npc.transform.position).normalized);
            if (turnAngle < 45f)
            {
                acceleration += Time.deltaTime * 2f;
                agent.speed = Mathf.Lerp(agent.speed, maxSpeed, acceleration);
            }
            else
            {
                // Giro brusco: pierde aceleración
                acceleration = 0f;
                agent.speed = 4f;
            }

            agent.SetDestination(player.position);
        }
        else
        {
            // Investigar última posición conocida
            agent.SetDestination(lastSeenPosition);
            if (Vector3.Distance(npc.transform.position, lastSeenPosition) < 1f)
            {
                nextState = new ThumperInvestigateState(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }

        // Ataque por contacto
        if (Vector3.Distance(npc.transform.position, player.position) < 1.2f)
        {
            Debug.Log("Thumper te muerde.");
            // Daño recurrente (en el juego ataca muy rápido)
        }
    }
}
