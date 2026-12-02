using UnityEngine;
using UnityEngine.AI;

public class EyelessDogAlertState : State
{
    private EyelessDogBrain brain;
    private Vector3 targetPos;
    private float waitTimer;
    private bool arrived;

    public EyelessDogAlertState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player, Vector3 _noisePos)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PURSUE;
        brain = npc.GetComponent<EyelessDogBrain>();
        targetPos = _noisePos;
    }

    public override void Enter()
    {
        agent.isStopped = false;
        agent.speed = brain.alertSpeed;
        arrived = false;
        waitTimer = 0f;

        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            targetPos = hit.position;

        agent.SetDestination(targetPos);
        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        brain.CheckContactDamage();

        // Regla 3: Estando alerta, si escucha otro ruido cercano -> Ataque
        if (brain.ConsumeNoise(out Vector3 newNoisePos))
        {
            float dist = Vector3.Distance(EyelessDogBrain.Flat(npc.transform.position), EyelessDogBrain.Flat(newNoisePos));
            if (dist <= brain.attackTriggerDistance)
            {
                nextState = new EyelessDogAttackState(npc, agent, animator, player, newNoisePos);
                stage = EVENT.EXIT;
                return;
            }
            else
            {
                // Si el ruido está lejos, simplemente actualiza el punto de investigación
                targetPos = newNoisePos;
                arrived = false;
                waitTimer = 0f;
                agent.isStopped = false;
                agent.SetDestination(targetPos);
            }
        }

        if (!arrived)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.6f)
            {
                arrived = true;
                agent.isStopped = true;
                animator.SetTrigger("isIdle"); // O animación de olfatear/escuchar
            }
        }
        else
        {
            waitTimer += Time.deltaTime;
            // Regla 2: Si no vuelve a escuchar nada, sigue patrullando
            if (waitTimer >= brain.alertWaitTime)
            {
                nextState = new EnemyPatrol(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }

    public override void Exit()
    {
        animator.ResetTrigger("isWalking");
        base.Exit();
    }
}