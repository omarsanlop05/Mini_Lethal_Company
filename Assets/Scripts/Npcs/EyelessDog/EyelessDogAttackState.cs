using UnityEngine;
using UnityEngine.AI;

public class EyelessDogAttackState : State
{
    private EyelessDogBrain brain;
    private Vector3 lungeTarget;
    private Vector3 lungeDir;
    private float timer;
    private bool isLunging;

    public EyelessDogAttackState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player, Vector3 _target)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.ATTACK;
        brain = npc.GetComponent<EyelessDogBrain>();
        lungeTarget = _target;
    }

    public override void Enter()
    {
        agent.ResetPath();
        agent.isStopped = true;
        isLunging = false;
        timer = 0f;

        if (brain.roarAudio != null) brain.roarAudio.Play();
        animator.SetTrigger("isRoaring");
        base.Enter();
    }

    public override void Update()
    {
        brain.CheckContactDamage();
        float dt = Time.deltaTime;

        if (!isLunging)
        {
            // Gira hacia el ruido mientras ruge
            Vector3 look = EyelessDogBrain.Flat(lungeTarget - npc.transform.position);
            if (look.sqrMagnitude > 0.01f)
                npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation, Quaternion.LookRotation(look), dt * 12f);

            timer += dt;
            if (timer >= brain.roarDuration)
            {
                isLunging = true;
                Vector3 flatDiff = EyelessDogBrain.Flat(lungeTarget - npc.transform.position);
                lungeDir = flatDiff.sqrMagnitude > 0.01f ? flatDiff.normalized : npc.transform.forward;
                lungeTarget += lungeDir * 2f; // Se pasa un poco del punto (overshoot)
                animator.SetTrigger("isRunning");
            }
        }
        else
        {
            // Embestida en línea recta usando agent.Move (respeta el NavMesh)
            agent.Move(lungeDir * brain.lungeSpeed * dt);

            float remaining = Vector3.Dot(lungeDir, EyelessDogBrain.Flat(lungeTarget - npc.transform.position));
            if (remaining <= 0.2f)
            {
                brain.hasUnprocessedNoise = false; // Limpia ruidos viejos del ataque
                nextState = new EyelessDogAlertState(npc, agent, animator, player, npc.transform.position);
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