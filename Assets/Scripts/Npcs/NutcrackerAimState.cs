using UnityEngine;
using UnityEngine.AI;

public class NutcrackerAimState : State
{
    private float aimTimer = 0f;
    private float aimDuration = 1.2f;

    public NutcrackerAimState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player) { name = STATE.ATTACK; }

    public override void Enter()
    {
        agent.isStopped = true; // se detiene para apuntar
        aimTimer = 0f;
        animator.SetTrigger("isAiming"); // o "isShooting" según tu animator
        base.Enter();
    }

    public override void Update()
    {
        // Mira al jugador mientras apunta
        Vector3 dir = player.position - npc.transform.position;
        dir.y = 0;
        npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation,
            Quaternion.LookRotation(dir), Time.deltaTime * 5f);

        aimTimer += Time.deltaTime;
        if (aimTimer >= aimDuration)
        {
            // Disparo
            Debug.Log("Nutcracker dispara.");
            // Aquí lógica de raycast/daño
            nextState = new NutcrackerPatrolState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
        else if (aimTimer > 0.3f)
        {
            // Si el jugador deja de moverse, el Nutcracker puede perder el objetivo
            Drive drive = player.GetComponent<Drive>();
            if (drive != null && Mathf.Abs(drive.currentSpeed) < 0.1f)
            {
                nextState = new NutcrackerPatrolState(npc, agent, animator, player);
                stage = EVENT.EXIT;
            }
        }
    }
}