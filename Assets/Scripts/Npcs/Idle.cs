using UnityEngine;
using UnityEngine.AI;

public class Idle : State
{
    
    public Idle(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player) : base(_npc, _agent, _animator, _player)
    {
        name = STATE.IDLE;
    }

    public override void Enter()
    {
        animator.SetTrigger("isIdle");
        base.Enter();
    }

    public override void Update()
    {
        if (Random.Range(0f, 1000f) < 10)
        {   Debug.Log("A caminar");
            nextState = new Patrol(npc,agent,animator,player);
           stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isIdle");
        base.Exit();
    }
}