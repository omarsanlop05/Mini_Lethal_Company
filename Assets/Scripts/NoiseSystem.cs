using System;
using UnityEngine;

/// <summary>
/// Bus global de ruidos. Cualquier script puede llamar:
///     NoiseSystem.Emit(posición, loudness);
/// "loudness" es el RADIO EN METROS en el que el ruido puede oírse.
/// Los enemigos con oído (Depredador Ciego) se suscriben a OnNoise.
///
/// Ejemplos para más adelante:
///   - encender/apagar un dispositivo:  NoiseSystem.Emit(pos, 12f);
///   - micrófono del jugador:           NoiseSystem.Emit(pos, volumen * 20f);
/// </summary>
public static class NoiseSystem
{
    public static event Action<Vector3, float> OnNoise;

    // Por si desactivas "Domain Reload" al entrar en Play: evita suscripciones fantasma.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { OnNoise = null; }

    public static void Emit(Vector3 position, float loudness)
    {
        if (loudness <= 0f) return;
        OnNoise?.Invoke(position, loudness);
    }
}
