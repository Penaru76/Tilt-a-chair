using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Текст")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Панели")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject gameOverPanel;

    void Start()
    {
        ShowPanel(GameState.Menu);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (scoreText != null) scoreText.text = $"Счёт: {gm.Score}";
        if (timerText != null) timerText.text = $"Время: {Mathf.CeilToInt(gm.TimeLeft)}";

        if (gm.State == GameState.GameOver && gameOverPanel != null && !gameOverPanel.activeSelf)
        {
            ShowPanel(GameState.GameOver);
            if (finalScoreText != null) finalScoreText.text = $"Итог: {gm.Score}";
        }
    }

    void ShowPanel(GameState state)
    {
        if (menuPanel != null) menuPanel.SetActive(state == GameState.Menu);
        if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing);
        if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);
    }

    public void OnStartClicked()
    {
        GameManager.Instance?.StartGame();
        ShowPanel(GameState.Playing);
    }

    public void OnRestartClicked()
    {
        GameManager.Instance?.RestartGame();
    }
}