using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Ссылки (заполнить в инспекторе)")]
    [SerializeField] private BallSpawner spawner;

    [Header("Настройки раунда")]
    [SerializeField] private float roundDuration = 60f;

    public GameState State { get; private set; } = GameState.Menu;
    public int Score { get; private set; }
    public float TimeLeft { get; private set; } = 60f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (State != GameState.Playing) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f) { TimeLeft = 0f; GameOver(); }
    }

    public void StartGame()
    {
        Score = 0;
        TimeLeft = roundDuration;
        State = GameState.Playing;
        spawner.StartSpawning();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void GameOver()
    {
        State = GameState.GameOver;
        spawner.StopSpawning();
    }

    public void AddScore(int points) => Score += points;
    public void RegisterTrap()
{
    Score = Mathf.Max(0, Score - 5);
}
    public void RegisterLost() { }
}