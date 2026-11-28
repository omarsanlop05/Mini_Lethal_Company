using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Patrol : State
{
    static List<GameObject> getCheckpoints()
    {
        List<GameObject> checkpoints = new List<GameObject>();
        checkpoints.AddRange(GameObject.FindGameObjectsWithTag("Checkpoint"));
        checkpoints = checkpoints.OrderBy(waypoint => waypoint.name).ToList();
        return checkpoints;
    }
    int currentCheckpointIndex = 0;
    static List<GameObject> allCheckpoints = getCheckpoints();
    public Patrol(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player) : base(_npc, _agent, _animator, _player)
    {
        name = STATE.PATROL;
        agent.speed = 2;
        agent.isStopped = false;
    }

    public override void Enter()
    {
        animator.SetTrigger("isWalking");
        base.Enter();
    }

    public override void Update()
    {
        if(agent.remainingDistance < 1)
        {
            if(currentCheckpointIndex == allCheckpoints.Count - 1)
            {
                currentCheckpointIndex = 0;
                nextState = new Idle(npc, agent, animator, player);
                agent.isStopped = true;
                stage = EVENT.EXIT;
            }
            else
            {
                currentCheckpointIndex ++;
            }
            agent.SetDestination(allCheckpoints[currentCheckpointIndex].transform.position);
        }

        if(CanSeePlayer()){
            Debug.Log("Ya te vi");
            nextState = new Pursue(npc,agent,animator,player);
            stage = EVENT.EXIT;
        }
    }
    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }


}