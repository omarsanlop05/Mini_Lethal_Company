using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Alerta: oyó un ruido moderado. Se desplaza a la fuente, busca un rato girando y vuelve a Pasivo.
/// Si oye otro ruido mientras tanto, redirige hacia el nuevo (CiegoAI sube noiseVersion).
/// </summary>
public class CiegoAlertState : State
{
    readonly CiegoAI ai;
    int seenVersion;
    bool arrived;
    float moveTime;
    float scanTimer;

    public CiegoAlertState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.PURSUE;
        ai = npc.GetComponent<CiegoAI>();
    }

    public override void Enter()
    {
        ai.SetColor(Color.yellow);
        agent.isStopped = false;
        agent.speed = ai.investigateSpeed;
        seenVersion = ai.noiseVersion;
        StartMoving();
        ai.Trigger("isRunning");
        base.Enter();
    }

    public override void Update()
    {
        ai.TryContactAttack();

        // Nuevo ruido: cambia de destino
        if (seenVersion != ai.noiseVersion)
        {
            seenVersion = ai.noiseVersion;
            agent.isStopped = false;
            StartMoving();
        }

        if (!arrived)
        {
            moveTime += Time.deltaTime;

            bool reached = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.8f;
            // Destino inalcanzable (p. ej. ruido sobre una plataforma): se queda en el punto más cercano
            bool blocked = moveTime > 1f && agent.velocity.sqrMagnitude < 0.01f;

            if (reached || blocked)
            {
                arrived = true;
                agent.isStopped = true;
                scanTimer = 0f;
            }
            return;
        }

        // Busca girando sobre sí mismo
        scanTimer += Time.deltaTime;
        npc.transform.Rotate(0f, ai.scanTurnSpeed * Time.deltaTime, 0f);

        if (scanTimer >= ai.scanTime)
        {
            nextState = new CiegoPassiveState(npc, agent, animator, player);
            stage = EVENT.EXIT;
        }
    }

    void StartMoving()
    {
        arrived = false;
        moveTime = 0f;

        Vector3 dest = ai.noiseTarget;
        if (NavMesh.SamplePosition(dest, out NavMeshHit hit, 6f, NavMesh.AllAreas)) dest = hit.position;
        agent.SetDestination(dest);
    }
}
