using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Pursue : State
{
    public Pursue(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player) : base(_npc, _agent, _animator, _player)
    {
        name = STATE.PURSUE;
        agent.speed = 5;
        agent.isStopped = false;
    }

    public override void Enter(){
        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update(){
        agent.SetDestination(player.position);
        if(agent.hasPath){
            if(CanAttackPlayer()){
                nextState = new Attack(npc,agent,animator,player);
                stage = EVENT.EXIT;
            }else if(!CanSeePlayer()){
                nextState = new Patrol(npc,agent,animator,player);
                stage = EVENT.EXIT;
            }
        }
    }

    public override void Exit(){
        animator.ResetTrigger("isRunning");
        base.Exit();
    }

   


}