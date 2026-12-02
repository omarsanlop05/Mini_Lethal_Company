using UnityEngine;
using UnityEngine.AI;

public class ThumperStunnedState : State
{
    private float stunDuration = 1.0f; // Se detiene por 1 segundo
    private float timer = 0f;

    public ThumperStunnedState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player, Transform[] _waypoints = null)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.SLEEP;
    }

    public override void Enter()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        timer = 0f;
        base.Enter();
    }

    public override void Update()
    {
        timer += Time.deltaTime;

        if (timer >= stunDuration)
        {
            // Verificar si el jugador sigue en su espacio de visión
            Vector3 dirToPlayer = player.position - npc.transform.position;
            float distance = dirToPlayer.magnitude;
            float angle = Vector3.Angle(npc.transform.forward, dirToPlayer);

            bool seesPlayer = distance < 20f && angle < 75f &&
                              EnemyPerception.HasLineOfSight(npc.transform, player, LayerMask.GetMask("Obstacle"));

            if (seesPlayer)
            {
                // Vuelve a intentar chocar con él (puedes mandarlo a AlertState o directo a ChargeState)
                nextState = new ThumperAlertState(npc, agent, animator, player);
            }
            else
            {
                // Si no lo ve, vuelve a su patrullaje
                // nextState = new BrackenPatrolState(npc, agent, animator, player, _waypoints);
            }
            stage = EVENT.EXIT;
        }
    }
}