using UnityEngine;
using UnityEngine.AI;

public class State
{   

    public enum STATE{
        IDLE, PATROL, PURSUE, ATTACK, SLEEP
    };

    public enum EVENT{
        ENTER, UPDATE, EXIT
    };


    public STATE name;
    protected EVENT stage;
    protected GameObject npc;
    protected Animator animator;
    protected Transform player;
    protected State nextState;
    protected NavMeshAgent agent;

    float visualDistance = 10.0f;
    float visualAngle = 30.0f;
    float shootingDistance = 7.0f;
    public State(GameObject _npc, NavMeshAgent _agent, Animator _animator, Transform _player){
        npc = _npc;
        agent = _agent;
        animator = _animator;
        player = _player;
        stage = EVENT.ENTER;
    }

    public virtual void Enter() {stage = EVENT.UPDATE;}
    public virtual void Update() {stage = EVENT.UPDATE;}
    public virtual void Exit() {stage = EVENT.EXIT;}

    public virtual State Process(){
        if(stage == EVENT.ENTER) Enter();
        if(stage == EVENT.UPDATE) Update();
        if(stage == EVENT.EXIT){
            Exit();
            return nextState;
        }
        return this;
    }

    public bool CanSeePlayer(){
        Vector3 direction = player.position - npc.transform.position;
        float angle = Vector3.Angle(npc.transform.forward, direction);
        if(direction.magnitude<visualDistance && angle <= visualAngle){
        return true;
        }
        return false;
    }

    public bool CanAttackPlayer(){
        Vector3 direction = player.position - npc.transform.position;
        return direction.magnitude < shootingDistance;
    }
}
