using UnityEngine;

public class Drive : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 100f;

    // Velocidad real en unidades/segundo (NO por frame)
    public float currentSpeed = 0f;

    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        currentSpeed = verticalInput * speed;

        float translation = currentSpeed * Time.deltaTime;

        float rotation = horizontalInput * rotationSpeed * Time.deltaTime;

        // Aplicar
        transform.Translate(0f, 0f, translation);
        transform.Rotate(0f, rotation, 0f);
    }
}

