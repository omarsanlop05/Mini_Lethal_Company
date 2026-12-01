using UnityEngine;

public static class EnemyPerception
{
    public static bool IsPlayerLookingAt(Transform player, Transform npc, float angleThreshold = 45f)
    {
        // Dirección horizontal al NPC (ignora altura)
        Vector3 dirToNpc = npc.position - player.position;
        dirToNpc.y = 0f;
        if (dirToNpc.sqrMagnitude < 0.0001f) return true;
        dirToNpc.Normalize();

        // Forward horizontal del jugador (ignora pitch)
        Vector3 fwd = player.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.0001f) return false;
        fwd.Normalize();

        float angle = Vector3.Angle(fwd, dirToNpc);
        if (angle > angleThreshold) return false;

        // LOS desde los "ojos" del jugador
        Vector3 origin = player.position + Vector3.up * 1.5f;
        Vector3 target = npc.position + Vector3.up * 1.5f;
        Vector3 rayDir = target - origin;
        float dist = rayDir.magnitude;
        if (dist < 0.01f) return true;
        rayDir /= dist;

        if (Physics.Raycast(origin, rayDir, dist, LayerMask.GetMask("Obstacle")))
            return false;

        return true;
    }

    public static bool HasLineOfSight(Transform from, Transform to, LayerMask obstacleMask)
    {
        Vector3 origin = from.position + Vector3.up * 1.5f;
        Vector3 target = to.position + Vector3.up * 1f;
        Vector3 dir = (target - origin).normalized;
        float dist = Vector3.Distance(origin, target);
        return !Physics.Raycast(origin, dir, dist, obstacleMask);
    }

    public static float PlayerNoiseLevel(Transform player, float speedThreshold = 2f)
    {
        Drive drive = player.GetComponent<Drive>();
        if (drive == null) return 0f;
        float speed = Mathf.Abs(drive.currentSpeed);
        return speed < speedThreshold ? 0f : speed;
    }
}