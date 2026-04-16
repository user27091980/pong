using UnityEngine;

public class IA : MonoBehaviour
{
    [SerializeField] float paddleSpeed = 5;
    
    // Ya no necesitamos asignar estos valores a mano
    float topBound;
    float bottomBound;

    private Ball ballPrefab;

    void Start()
    {
        ballPrefab = GameObject.FindObjectOfType<Ball>();

        // Cálculo automático de límites basado en la cámara
        float screenHeight = Camera.main.orthographicSize;
        float paddleHalfHeight = GetComponent<SpriteRenderer>().bounds.extents.y;
        
        topBound = screenHeight - paddleHalfHeight;
        bottomBound = -screenHeight + paddleHalfHeight;
    }

    void Update()
    {
        if (ballPrefab == null)
        {
            ballPrefab = GameObject.FindObjectOfType<Ball>();
            return; // Si no hay bola, no hace nada
        }

        float ballY = ballPrefab.transform.position.y;
        float currentY = transform.position.y;

        // Seguir la posición Y de la bola
        if (currentY < ballY)
        {
            transform.Translate(Vector2.up * paddleSpeed * Time.deltaTime);
        }
        else if (currentY > ballY)
        {
            transform.Translate(Vector2.down * paddleSpeed * Time.deltaTime);
        }

        // Aplicar límites automáticos (Clamping)
        float clampedY = Mathf.Clamp(transform.position.y, bottomBound, topBound);
        transform.position = new Vector2(transform.position.x, clampedY);
    }
}
