using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float initialSpeed = 10f; // Velocidad inicial
    [SerializeField] private float yForceRange = 5f;   // Variación aleatoria en Y

    private float leftBound;
    private float rightBound;
    private Rigidbody2D ballRb;

    // Delegado y evento para el marcador
    public delegate void ScoreAction(string side);
    public static event ScoreAction OnScored;

    void Start()
    {
        ballRb = GetComponent<Rigidbody2D>();

        // 1. Calcular límites laterales automáticamente según la cámara
        float screenHeight = Camera.main.orthographicSize;
        float screenWidth = screenHeight * Camera.main.aspect;

        leftBound = -screenWidth - 1f;  // Un pequeño margen extra
        rightBound = screenWidth + 1f;

        // 2. Lanzar la bola al inicio
        LaunchBall();
    }

    void LaunchBall()
    {
        // Elegir dirección horizontal aleatoria (izquierda o derecha)
        float directionX = Random.Range(0, 2) == 0 ? -1 : 1;
        // Elegir ángulo vertical aleatorio
        float directionY = Random.Range(-0.5f, 0.5f);

        Vector2 launchDirection = new Vector2(directionX, directionY).normalized;
        ballRb.linearVelocity = launchDirection * initialSpeed;
    }

    void Update()
    {
        // Verificar si alguien ha marcado gol
        if (transform.position.x < leftBound)
        {
            OnScored?.Invoke("left");
            Destroy(gameObject);
        }
        else if (transform.position.x > rightBound)
        {
            OnScored?.Invoke("right");
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Solo calculamos el rebote especial si golpeamos una pala
        // (Asegúrate de que tus palas tengan el Tag "Player" o el nombre correcto)
        if (collision.gameObject.name.Contains("Paddle") || collision.gameObject.CompareTag("Player"))
        {
            // 1. Invertir la dirección X (para que siempre rebote hacia el otro lado)
            float directionX = (transform.position.x > 0) ? -1f : 1f;

            // 2. Calcular dónde golpeó la bola respecto al centro de la pala (Y)
            // Si golpea arriba, sale hacia arriba. Si golpea abajo, sale hacia abajo.
            float hitPointY = transform.position.y - collision.transform.position.y;
            float paddleHeight = collision.collider.bounds.size.y;
            float directionY = hitPointY / (paddleHeight / 2);

            // 3. Aplicar la nueva velocidad combinada
            Vector2 newDirection = new Vector2(directionX, directionY).normalized;
            ballRb.linearVelocity = newDirection * initialSpeed;
        }
        else
        {
            // Si golpea las paredes superior/inferior, mantenemos la velocidad constante
            ballRb.linearVelocity = ballRb.linearVelocity.normalized * initialSpeed;
        }
    }

}
