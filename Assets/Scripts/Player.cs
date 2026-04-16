using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float paddleSpeed = 20f; // Aumentada para que se note el movimiento en áreas grandes
    float topBound;
    float bottomBound;

    void Start()
    {
        // 1. Obtener la altura de la cámara en unidades del mundo
        Camera mainCam = Camera.main;
        float screenHeight = mainCam.orthographicSize; // Distancia del centro al borde superior

        // 2. Calcular límites (restando un poco para que la pala no se salga a medias)
        float paddleHalfHeight = transform.localScale.y / 2;
        topBound = screenHeight - paddleHalfHeight;
        bottomBound = -screenHeight + paddleHalfHeight;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveInput = 0;
        if (keyboard.wKey.isPressed) moveInput = 1;
        else if (keyboard.sKey.isPressed) moveInput = -1;

        // Movimiento
        float newY = transform.position.y + (moveInput * paddleSpeed * Time.deltaTime);
        
        // Clamping automático con los valores calculados
        float clampedY = Mathf.Clamp(newY, bottomBound, topBound);
        transform.position = new Vector2(transform.position.x, clampedY);
    }
}
