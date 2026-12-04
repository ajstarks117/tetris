
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Stats UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text linesText;
    [SerializeField] private TMP_Text statusText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button restartButton;

    public int Score { get; private set; }
    public int TotalLines { get; private set; }

    private bool gameOver;

    private void OnEnable()
    {
        GameEvents.LinesCleared += OnLinesCleared;
        GameEvents.GameOver += OnGameOver;
        GameEvents.BombBlocksDestroyed += OnBombBlocksDestroyed;

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        GameEvents.LinesCleared -= OnLinesCleared;
        GameEvents.GameOver -= OnGameOver;
        GameEvents.BombBlocksDestroyed -= OnBombBlocksDestroyed;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateStatsUI();

        if (statusText != null)
            statusText.text = "STATUS  PLAYING";
    }

    private void OnBombBlocksDestroyed(int count)
    {
        Score += count * 10;
        UpdateStatsUI();
    }

    private void OnLinesCleared(int count)
    {
        TotalLines += count;

        switch (count)
        {
            case 1:
                Score += 100;
                break;

            case 2:
                Score += 300;
                break;

            case 3:
                Score += 500;
                break;

            case 4:
                Score += 800;
                break;
        }

        UpdateStatsUI();
    }

    private void OnGameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        if (statusText != null)
            statusText.text = "STATUS  GAME OVER";

        if (finalScoreText != null)
            finalScoreText.text = $"FINAL SCORE: {Score}";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    private void UpdateStatsUI()
    {
        if (scoreText != null)
            scoreText.text = $"SCORE  {Score}";

        if (linesText != null)
            linesText.text = $"LINES  {TotalLines}";
    }

    private void RestartGame()
    {
        GameEvents.ClearSubscribers();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
