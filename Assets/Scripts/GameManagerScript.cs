using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Puntuación")]
    [SerializeField] private int playerScore = 0; 
    [SerializeField] private int aIScore = 0;     
    [SerializeField] private int targetScore = 5; 

    [Header("Interfaz UI")]
    [SerializeField] private TextMeshProUGUI playerScoreText; 
    [SerializeField] private TextMeshProUGUI aiScoreText;     
    [SerializeField] private GameObject gameOverScreen;      

    [Header("Configuración")]
    [SerializeField] private GameObject ballPrefab; 

    public delegate void GameOver();
    public static event GameOver OnGameOver;

    private bool isGameOver = false;

    private void Start()
    {
        // 1. Resetear puntuación visual al empezar
        UpdateScores(); 
        Instantiate(ballPrefab, Vector3.zero, Quaternion.identity);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
    }

    private void UpdateScores()
    {
        // 2. Comprobar que las referencias no sean nulas antes de asignar
        if (playerScoreText != null) playerScoreText.text = playerScore.ToString();
        if (aiScoreText != null) aiScoreText.text = aIScore.ToString();

        if (playerScore >= targetScore || aIScore >= targetScore)
        {
            isGameOver = true;
            OnGameOver?.Invoke();
            if (gameOverScreen != null) gameOverScreen.SetActive(true);
        }
    }

    private void OnEnable() { Ball.OnScored += OnScored; }
    private void OnDisable() { Ball.OnScored -= OnScored; }

    private void OnScored(string side)
    {
        if (isGameOver) return;

        // LÓGICA DE PUNTOS:
        // Si sale por la izquierda (left), el punto es para la IA (derecha).
        // Si sale por la derecha (right), el punto es para el Player (izquierda).
        if (side == "left") 
        {
            aIScore++;
        }
        else 
        {
            playerScore++;
        }

        UpdateScores();

        if (!isGameOver)
        {
            StartCoroutine(SpawnBall());
        }
    }

    private IEnumerator SpawnBall()
    {
        yield return new WaitForSeconds(1.0f);
        // 3. Importante: Crear la bola en el centro (0,0,0)
        Instantiate(ballPrefab, Vector3.zero, Quaternion.identity);
    }

    public void RestartGame()
{
    Debug.Log("Reiniciando partida..."); // Esto aparecerá en la consola si el botón funciona
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

}
