using UnityEngine;
using UnityEngine.AI;

public class EyelessDogChaseState : State
{
    private Vector3 lastHeardPosition;
    private float suspicionTimer = 0f;
    private float suspicionThreshold = 2f;

    public EyelessDogChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 6f;
        lastHeardPosition = player.position;
        base.Enter();
    }

    public override void Update()
    {
        float noise = EnemyPerception.PlayerNoiseLevel(player, speedThreshold: 2f);

        if (noise > 0f)
        {
            // Cada ruido "reinicia" su noción de la posición
            lastHeardPosition = player.position;
            suspicionTimer = 0f; // se mantiene alerta
        }
        else
        {
            suspicionTimer += Time.deltaTime;
            if (suspicionTimer >= suspicionThreshold)
            {
                // Pierde el rastro
                nextState = new EyelessDogPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
        }

        agent.SetDestination(lastHeardPosition);

        // Ataque por contacto
        if (Vector3.Distance(npc.transform.position, player.position) < 1.2f)
        {
            Debug.Log("Eyeless Dog te embistió.");
            // Lógica de daño
        }
    }
}