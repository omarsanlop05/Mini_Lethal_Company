using UnityEngine;

public class LOSDebug : MonoBehaviour
{
    public Transform player;
    public Color colorLibre = Color.green;
    public Color colorBloqueado = Color.red;

    void Update()
    {
        if (player == null) return;

        LayerMask obstacleMask = LayerMask.GetMask("Obstacle");

        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 target = player.position + Vector3.up * 1f;
        Vector3 dir = (target - origin).normalized;
        float dist = Vector3.Distance(origin, target);

        bool blocked = Physics.Raycast(origin, dir, out RaycastHit hit, dist, obstacleMask);

        Debug.DrawLine(origin, blocked ? hit.point : target, blocked ? colorBloqueado : colorLibre);

        if (blocked && Time.frameCount % 30 == 0)
            Debug.Log($"[LOSDebug] Bloqueado por '{hit.collider.name}' en layer '{LayerMask.LayerToName(hit.collider.gameObject.layer)}' | mask.value = {obstacleMask.value}");
    }
}