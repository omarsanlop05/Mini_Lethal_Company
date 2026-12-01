using UnityEngine;

public static class EnemyPerception
{
    public static bool IsPlayerLookingAt(Transform player, Transform npc, float angleThreshold = 25f)
    {
        Vector3 dirToNpc = (npc.position - player.position).normalized;
        float angle = Vector3.Angle(player.forward, dirToNpc);
        if (angle > angleThreshold) return false;

        Vector3 origin = player.position + Vector3.up * 1.5f;
        Vector3 target = npc.position + Vector3.up * 1.5f;
        Vector3 dir = (target - origin).normalized;

        if (Physics.Raycast(origin, dir, Vector3.Distance(origin, target), LayerMask.GetMask("Obstacle")))
            return false;

        return true;
    }

    public static bool HasLineOfSight(Transform from, Transform to, LayerMask obstacleMask)
    {
        Vector3 origin = from.position + Vector3.up * 1.5f;
        Vector3 target = to.position + Vector3.up * 1f;
        Vector3 dir = (target - origin).normalized;
        float dist = Vector3.Distance(origin, target);

        // Diagnóstico de máscara rota (una sola vez por frame, no spam)
        if (obstacleMask.value == 0 && Time.frameCount % 60 == 0)
        {
            Debug.LogError("[EnemyPerception] LayerMask.GetMask(\"Obstacle\") = 0. " +
                           "La capa 'Obstacle' no existe o el nombre no coincide exacto. " +
                           "Revisa Project Settings → Tags and Layers.");
        }

        // Golpe contra la máscara configurada
        if (Physics.Raycast(origin, dir, out RaycastHit hit, dist, obstacleMask))
        {
            if (Time.frameCount % 30 == 0)
                Debug.Log($"[LOS] BLOQUEADO por '{hit.collider.name}' " +
                          $"(layer '{LayerMask.LayerToName(hit.collider.gameObject.layer)}') " +
                          $"| mask.value = {obstacleMask.value}");
            return false;
        }

        // Diagnóstico secundario: ¿hay ALGO entre medio que la máscara no detectó?
        if (Physics.Raycast(origin, dir, out RaycastHit hitAny, dist, ~0))
        {
            if (Time.frameCount % 30 == 0)
                Debug.LogWarning($"[LOS] Libre para mask, PERO '{hitAny.collider.name}' " +
                                 $"(layer '{LayerMask.LayerToName(hitAny.collider.gameObject.layer)}') " +
                                 $"está entre medio. Ese collider NO está en 'Obstacle'.");
        }

        return true;
    }

    public static float PlayerNoiseLevel(Transform player, float speedThreshold = 2f)
    {
        Drive drive = player.GetComponent<Drive>();
        if (drive == null) return 0f;
        float speed = Mathf.Abs(drive.currentSpeed);
        if (speed < speedThreshold) return 0f;
        return speed;
    }
}