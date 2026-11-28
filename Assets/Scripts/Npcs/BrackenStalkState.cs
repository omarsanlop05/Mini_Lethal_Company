using UnityEngine;
using UnityEngine.AI;

public class BrackenStalkState : State
{
    private float stareTimer = 0f;
    private float stareLimit = 2f;
    private float retreatDistance = 8f;

    public BrackenStalkState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.PURSUE; } // reutilizamos el enum

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 3.5f;
        animator.SetTrigger("isWalking"); // o animación de sigilo
        base.Enter();
    }

    public override void Update()
    {
        bool playerLooking = EnemyPerception.IsPlayerLookingAt(player, npc.transform);

        if (playerLooking)
        {
            stareTimer += Time.deltaTime;
            if (stareTimer >= stareLimit)
            {
                // Se enfurece: pasa a persecución agresiva
                nextState = new BrackenChaseState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
            else if (stareTimer > 0.3f)
            {
                // Retrocede al ser mirado brevemente
                nextState = new BrackenRetreatState(npc, agent, animator, player);
                stage = EVENT.EXIT;
                return;
            }
        }
        else
        {
            stareTimer = 0f; // pierde el enfado si dejan de mirarlo
        }

        // Si no lo miran, se acerca sigilosamente al jugador
        if (!playerLooking)
        {
            Vector3 behindPlayer = player.position - player.forward * 2f;
            agent.SetDestination(behindPlayer);
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }
}