using UnityEngine;
using UnityEngine.AI;

public class CoilHeadRestState : State
{
    private float restDuration = 5f;
    private float timer = 0f;

    public CoilHeadRestState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { }

    public override void Enter()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        animator.speed = 1f;
        animator.SetTrigger("isIdle");
        timer = 0f;
        base.Enter();
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        if (timer >= restDuration)
        {
            nextState = new EnemyPatrol(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isIdle");
        base.Exit();
    }
}