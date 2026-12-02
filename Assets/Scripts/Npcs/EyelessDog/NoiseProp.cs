using UnityEngine;

/// <summary>
/// Objeto que hace ruido al caer o chocar (barriles, cajas...). Necesita Rigidbody.
/// Más impulso de impacto = más ruido (hasta Max Loudness).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class NoiseProp : MonoBehaviour
{
    public float baseLoudness = 12f;
    public float maxLoudness = 25f;
    [Tooltip("Impactos más suaves que esto no hacen ruido")]
    public float minImpulse = 1.5f;
    public float loudnessPerImpulse = 1.5f;
    public float cooldown = 0.4f;
    [Tooltip("Ignora los choques de los primeros segundos (asentarse al empezar)")]
    public float ignoreAtStartSeconds = 1f;

    float startTime;
    float nextTime;

    void Start() { startTime = Time.time; }

    void OnCollisionEnter(Collision c)
    {
        if (Time.time - startTime < ignoreAtStartSeconds || Time.time < nextTime) return;

        float impulse = c.impulse.magnitude;
        if (impulse < minImpulse) return;

        nextTime = Time.time + cooldown;
        float loudness = Mathf.Min(maxLoudness, baseLoudness + impulse * loudnessPerImpulse);
        NoiseSystem.Emit(transform.position, loudness);
    }

    /// <summary>Para provocar el ruido desde otro script (p. ej. al soltar el objeto).</summary>
    public void MakeNoise() { NoiseSystem.Emit(transform.position, baseLoudness); }
}
