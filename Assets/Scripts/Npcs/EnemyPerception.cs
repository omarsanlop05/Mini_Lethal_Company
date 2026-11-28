using UnityEngine;

public static class EnemyPerception
{
    // Devuelve true si el jugador está mirando directamente al NPC
    public static bool IsPlayerLookingAt(Transform player, Transform npc, float angleThreshold = 25f)
    {
        Vector3 dirToNpc = (npc.position - player.position).normalized;
        float angle = Vector3.Angle(player.forward, dirToNpc);
        return angle <= angleThreshold;
    }

    // Línea de visión libre de obstáculos entre NPC y jugador
    public static bool HasLineOfSight(Transform npc, Transform player, LayerMask obstacleMask)
    {
        Vector3 origin = npc.position + Vector3.up * 1.5f; // punto medio aproximado
        Vector3 target = player.position + Vector3.up * 1f;
        Vector3 dir = (target - origin).normalized;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, Vector3.Distance(origin, target), obstacleMask))
            return false; // algo bloquea

        return true;
    }

    // Ruido aproximado del jugador basado en su velocidad (para Eyeless Dog)
    public static float PlayerNoiseLevel(Transform player, float speedThreshold = 2f)
    {
        Drive drive = player.GetComponent<Drive>();
        if (drive == null) return 0f;

        float speed = Mathf.Abs(drive.currentSpeed);
        if (speed < speedThreshold) return 0f; // caminar agachado o quieto no hace ruido

        return speed;
    }
}