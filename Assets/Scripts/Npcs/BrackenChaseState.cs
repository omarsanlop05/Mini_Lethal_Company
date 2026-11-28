using UnityEngine;
using UnityEngine.AI;

public class BrackenChaseState : State
{
    public BrackenChaseState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.ATTACK; }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = 7f;
        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        agent.SetDestination(player.position);

        if (Vector3.Distance(npc.transform.position, player.position) < 1.5f)
        {
            // Muerte instantánea / daño letal
            Debug.Log("Bracken te ha roto el cuello.");
            // Aquí llamarías a tu sistema de daño/muerte del jugador
        }
        else if (!CanSeePlayer()) // si pierde de vista, vuelve a acechar
        {
            nextState = new BrackenStalkState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }
}