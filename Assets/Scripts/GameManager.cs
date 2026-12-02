using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Giao diện (UI)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Điểm số & Tốc độ")]
    [SerializeField] private float scoreSpeed = 10f;
    [SerializeField] private float initialSpeed = 7f;
    [SerializeField] private float speedIncreaseRate = 0.25f;
    [SerializeField] private float maxSpeed = 18f;

    private float score;
    private bool isGameOver;

    public bool IsGameOver => isGameOver;
    public float GameSpeed { get; private set; }

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        GameSpeed = initialSpeed;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (isGameOver)
        {
            // Nhấn phím R để chơi lại nhanh
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return;
        }

        // Tăng dần tốc độ chạy theo thời gian (không vượt quá maxSpeed)
        GameSpeed = Mathf.Min(maxSpeed, GameSpeed + speedIncreaseRate * Time.deltaTime);

        // Cộng điểm theo thời gian sống sót
        score += scoreSpeed * Time.deltaTime;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            // Định dạng 5 chữ số kiểu Dino Chrome (VD: 00042)
            scoreText.text = Mathf.FloorToInt(score).ToString("D5");
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        // Đóng băng toàn bộ thời gian & chuyển động trong game
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        // Phải trả Time.timeScale về 1 trước khi load lại Scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
