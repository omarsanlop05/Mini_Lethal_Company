using UnityEngine;
using UnityEngine.Events;

/// <summary>Vida mínima para probar enemigos. Reemplázala por la de tu juego cuando la tengas.</summary>
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health;
    public UnityEvent onDeath;

    void Awake() { health = maxHealth; }

    public void TakeDamage(float amount)
    {
        if (health <= 0f) return;

        health = Mathf.Max(0f, health - amount);
        Debug.Log("Jugador recibió " + amount + " de daño. Vida: " + health + "/" + maxHealth);

        if (health <= 0f)
        {
            Debug.Log("Jugador muerto");
            onDeath?.Invoke();
        }
    }
}
