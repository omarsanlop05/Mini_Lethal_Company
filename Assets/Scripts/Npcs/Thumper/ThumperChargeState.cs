using UnityEngine;
using UnityEngine.AI;

public class ThumperChargeState : State
{
    private Vector3 chargeDirection;
    private float currentSpeed = 4f;
    private float maxSpeed = 18f;
    private float accelerationRate = 6f;
    private float stuckTimer = 0f;

    public ThumperChargeState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PURSUE;
    }

    public override void Enter()
    {
        agent.isStopped = true;
        agent.ResetPath(); // Limpia cualquier ruta pendiente para evitar conflictos con agent.Move
        currentSpeed = 4f;
        stuckTimer = 0f;

        chargeDirection = player.position - npc.transform.position;
        chargeDirection.y = 0f;
        chargeDirection.Normalize();

        if (chargeDirection != Vector3.zero)
            npc.transform.rotation = Quaternion.LookRotation(chargeDirection);

        animator.SetTrigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        // 1. Aumentar velocidad progresivamente
        currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, accelerationRate * Time.deltaTime);

        // 2. Comprobar choque frontal (capa Obstacle o Default)
        Vector3 origin = npc.transform.position + Vector3.up * 1f;
        float checkDistance = (currentSpeed * Time.deltaTime) + 0.6f;
        int wallMask = LayerMask.GetMask("Obstacle", "Default");

        if (Physics.SphereCast(origin, 0.4f, chargeDirection, out RaycastHit hit, checkDistance, wallMask))
        {
            if (hit.transform != player && !hit.transform.IsChildOf(player))
            {
                TriggerStun();
                return;
            }
        }

        // 3. Mover y verificar si se quedó atorado en el borde del NavMesh
        Vector3 prevPos = npc.transform.position;
        agent.Move(chargeDirection * currentSpeed * Time.deltaTime);
        float movedDistance = Vector3.Distance(prevPos, npc.transform.position);

        // Si intentó avanzar pero casi no se movió (borde del NavMesh o esquina), se aturdió contra el límite
        if (movedDistance < (currentSpeed * Time.deltaTime) * 0.25f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= 0.08f)
            {
                TriggerStun();
                return;
            }
        }
        else
        {
            stuckTimer = 0f;
        }

        // 4. Comprobar choque con el jugador
        if (Vector3.Distance(npc.transform.position, player.position) < 1.3f)
        {
            Debug.Log("¡Thumper chocó con el jugador y le hizo daño!");
            // player.GetComponent<PlayerHealth>()?.TakeDamage(25);

            // Detiene la embestida tras golpear para que vuelva a apuntar
            TriggerStun();
        }
    }

    private void TriggerStun()
    {
        nextState = new ThumperStunnedState(npc, agent, animator, player);
        stage = EVENT.EXIT;
    }

    public override void Exit()
    {
        animator.ResetTrigger("isRunning");
        base.Exit();
    }
}