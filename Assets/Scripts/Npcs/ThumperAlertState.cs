using UnityEngine;
using UnityEngine.AI;

public class ThumperAlertState : State
{
    private float windUpTime = 0.6f; // Tiempo que se detiene al ver al jugador
    private float timer = 0f;

    public ThumperAlertState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.IDLE;
    }

    public override void Enter()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        timer = 0f;
        animator.SetTrigger("isIdle");
        base.Enter();
    }

    public override void Update()
    {
        timer += Time.deltaTime;

        // Mira hacia el jugador mientras se prepara
        Vector3 lookDir = player.position - npc.transform.position;
        lookDir.y = 0f;
        if (lookDir != Vector3.zero)
        {
            npc.transform.rotation = Quaternion.Slerp(
                npc.transform.rotation,
                Quaternion.LookRotation(lookDir),
                Time.deltaTime * 8f
            );
        }

        if (timer >= windUpTime)
        {
            nextState = new ThumperChargeState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isIdle");
        base.Exit();
    }
}