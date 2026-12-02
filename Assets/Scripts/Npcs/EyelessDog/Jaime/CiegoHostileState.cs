using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Hostil: Rugido -> Embestida 1 (en línea recta al origen del sonido) -> pausa corta ->
/// Embestida 2 (a un punto al azar del área circundante) -> vuelve a Pasivo.
/// Durante la secuencia ignora nuevos ruidos y golpea a quien toque.
/// Las embestidas son rectas y usan agent.Move, así que el NavMesh le impide salir de su zona
/// y subirse a plataformas.
/// </summary>
public class CiegoHostileState : State
{
    enum Phase { Roar, Charge1, Pause, Charge2 }

    readonly CiegoAI ai;
    Phase phase;
    float timer;
    Vector3 origin;

    // Embestida actual
    Vector3 chargeDir;
    Vector3 chargeTarget;

    // Detección de choque (compara lo avanzado el frame anterior con lo esperado)
    Vector3 lastPos;
    float lastExpected;
    bool hasLast;
    float stuckTimer;

    public CiegoHostileState(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player)
        : base(_npc, _agent, _anim, _player)
    {
        name = STATE.ATTACK;
        ai = npc.GetComponent<CiegoAI>();
    }

    public override void Enter()
    {
        agent.ResetPath();
        agent.isStopped = true;   // las embestidas se hacen con agent.Move

        origin = ai.noiseTarget;
        phase = Phase.Roar;
        timer = 0f;

        ai.SetColor(Color.red);
        ai.PlayRoar();
        ai.Trigger("isRoaring");
        base.Enter();
    }

    public override void Update()
    {
        float dt = Time.deltaTime;
        ai.TryContactAttack();

        switch (phase)
        {
            case Phase.Roar:
                FaceTowards(origin, dt);
                timer += dt;
                if (timer >= ai.roarTime) StartCharge(origin, Phase.Charge1);
                break;

            case Phase.Charge1:
            case Phase.Charge2:
                if (StepCharge(dt))
                {
                    if (phase == Phase.Charge1)
                    {
                        phase = Phase.Pause;
                        timer = 0f;
                    }
                    else
                    {
                        Finish();
                    }
                }
                break;

            case Phase.Pause:
                timer += dt;
                if (timer >= ai.pauseBetweenCharges) StartCharge(PickSecondTarget(), Phase.Charge2);
                break;
        }
    }

    // ───────────── Embestida ─────────────

    void StartCharge(Vector3 target, Phase next)
    {
        Vector3 pos = npc.transform.position;
        Vector3 flat = CiegoAI.Flat(target - pos);

        chargeDir = flat.sqrMagnitude > 0.01f
            ? flat.normalized
            : CiegoAI.Flat(npc.transform.forward).normalized;
        if (chargeDir == Vector3.zero) chargeDir = Vector3.forward;

        // Se pasa un poco del objetivo
        chargeTarget = pos + flat + chargeDir * ai.chargeOvershoot;

        hasLast = false;
        stuckTimer = 0f;
        phase = next;

        npc.transform.rotation = Quaternion.LookRotation(chargeDir);
        ai.Trigger("isRunning");
    }

    /// <summary>Avanza un frame en línea recta. Devuelve true cuando la embestida terminó.</summary>
    bool StepCharge(float dt)
    {
        Vector3 pos = npc.transform.position;

        // ¿Ya llegó (o se pasó) del objetivo?
        if (Vector3.Dot(chargeDir, CiegoAI.Flat(chargeTarget - pos)) <= 0.2f) return true;

        // ¿Chocó con una pared o con el borde del NavMesh?
        if (hasLast && lastExpected > 0.01f)
        {
            float moved = CiegoAI.Flat(pos - lastPos).magnitude;
            if (moved < lastExpected * 0.4f) stuckTimer += dt; else stuckTimer = 0f;
            if (stuckTimer >= 0.1f) return true;
        }

        Vector3 step = chargeDir * ai.chargeSpeed * dt;
        lastPos = pos;
        lastExpected = step.magnitude;
        hasLast = true;

        agent.Move(step);
        return false;
    }

    /// <summary>Punto al azar alrededor del origen del ruido, alcanzable en línea recta.</summary>
    Vector3 PickSecondTarget()
    {
        for (int i = 0; i < 12; i++)
        {
            float ang = Random.Range(0f, Mathf.PI * 2f);
            float r = Random.Range(ai.minSecondChargeDistance, ai.secondChargeRadius);
            Vector3 cand = origin + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * r;

            if (NavMesh.SamplePosition(cand, out NavMeshHit hit, 2f, NavMesh.AllAreas) &&
                !NavMesh.Raycast(agent.nextPosition, hit.position, out NavMeshHit _, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return origin;
    }

    void FaceTowards(Vector3 worldPoint, float dt)
    {
        Vector3 look = CiegoAI.Flat(worldPoint - npc.transform.position);
        if (look.sqrMagnitude < 0.0001f) return;
        npc.transform.rotation = Quaternion.Slerp(
            npc.transform.rotation, Quaternion.LookRotation(look), dt * 10f);
    }

    void Finish()
    {
        ai.ignoreNoiseUntil = Time.time + ai.cooldownAfterHostile;
        nextState = new CiegoPassiveState(npc, agent, animator, player);
        stage = EVENT.EXIT;
    }
}
