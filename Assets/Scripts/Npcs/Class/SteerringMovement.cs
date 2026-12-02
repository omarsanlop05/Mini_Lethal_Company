using UnityEngine;
using UnityEngine.AI;
using Vector3 = UnityEngine.Vector3;

public class SteerringMovement : MonoBehaviour
{
    NavMeshAgent agent;

    // --- Suavizado ---
    public float repathThreshold = 0.5f;
    public float persueRefresh   = 0.15f;

    private float persueTimer = 0f;
    private Vector3 lastDestination;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        lastDestination = transform.position;
    }

    public void Seek(Vector3 location)
    {
        if (Vector3.Distance(lastDestination, location) < repathThreshold)
            return;

        lastDestination = location;
        agent.SetDestination(location);
    }

    public void SeekForce(Vector3 location)
    {
        lastDestination = location;
        agent.SetDestination(location);
    }

    public void Persue(GameObject target)
    {
        if (target == null) return;

        persueTimer += Time.deltaTime;
        if (persueTimer < persueRefresh)
            return;    

        persueTimer = 0f;

        Vector3 targetDir = target.transform.position - transform.position;

        float currentSpeed = 0f;
        Drive drive = target.GetComponent<Drive>();
        if (drive != null)
            currentSpeed = drive.currentSpeed;

        float lookAhead = targetDir.magnitude / (agent.speed + currentSpeed);

        float toTargetAngle = Vector3.Angle(transform.forward, targetDir);

        if (toTargetAngle > 90f || currentSpeed <= Mathf.Epsilon)
        {
            Seek(target.transform.position);
            return;
        }

        Vector3 persue = target.transform.position
                       + target.transform.forward * (lookAhead * 5f);

        Seek(persue);
    }

    public void Evade(GameObject target, float speed)
    {
        if (target == null) return;

        persueTimer += Time.deltaTime;
        if (persueTimer < persueRefresh)
            return;

        persueTimer = 0f;
        Vector3 targetDir = target.transform.position - transform.position;

        float lookAhead = targetDir.magnitude / (agent.speed + speed);

        Flee(target.transform.position + target.transform.forward * (lookAhead * 5f));
    }

    public void Warden()
    {
        float wardenRadius   = 10f;
        float wardenDistance = 20f;
        float wanderJitter   = 5f;

        Vector3 wanderTarget = new Vector3(
            Random.Range(-1f, 1f) * wanderJitter,
            0f,
            Random.Range(-1f, 1f) * wanderJitter
        );

        wanderTarget.Normalize();
        wanderTarget *= wardenRadius;

        Vector3 targetLocal = wanderTarget + new Vector3(0f, 0f, wardenDistance);
        Vector3 targetWorld = transform.TransformPoint(targetLocal);

        SeekForce(targetWorld);
    }

    public void Hide(GameObject target, GameObject[] hiddingSpots)
    {
        if (target == null || hiddingSpots == null || hiddingSpots.Length == 0)
        {
            return;
        }

        persueTimer += Time.deltaTime;
        if (persueTimer < persueRefresh)
            return;

        persueTimer = 0f;

        float closestDistance = Mathf.Infinity;
        Vector3 chosenSpot = transform.position;

        for (int i = 0; i < hiddingSpots.Length; i++)
        {
            if (hiddingSpots[i] == null) continue;

            Vector3 hideDirection = hiddingSpots[i].transform.position
                                  - target.transform.position;

            Vector3 hidePosition = hiddingSpots[i].transform.position
                                 + hideDirection.normalized * 5f;

            float distance = Vector3.Distance(
                transform.position,
                hiddingSpots[i].transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                chosenSpot = hidePosition;
            }
        }

        Seek(chosenSpot);
    }
    
    public void Flee(Vector3 location)
    {
        Vector3 fleeVector = transform.position - location;
        Vector3 fleeTarget = transform.position + fleeVector.normalized * 10f;

        agent.SetDestination(fleeTarget);
        lastDestination = fleeTarget;
    }
}