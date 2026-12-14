using System.Collections;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public static BallSpawner Instance { get; private set; }

    [Header("Префабы шаров (3 типа)")]
    [SerializeField] private GameObject[] ballPrefabs;

    [Header("Точка спавна")]
    [SerializeField] private Transform spawnPoint;

    [Header("Настройки")]
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int maxBalls = 12;
    [SerializeField] private float spawnRadius = 1.2f;

    private int activeBalls = 0;
    private bool isSpawning = false;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void StartSpawning()
    {
        if (isSpawning) return;
        isSpawning = true;
        StartCoroutine(SpawnLoop());
    }

    public void StopSpawning() => isSpawning = false;

    private IEnumerator SpawnLoop()
    {
        while (isSpawning)
        {
            if (activeBalls < maxBalls) SpawnBall();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnBall()
    {
        GameObject prefab = ballPrefabs[Random.Range(0, ballPrefabs.Length)];
        Vector3 pos = spawnPoint.position + new Vector3(
            Random.Range(-spawnRadius, spawnRadius), 0f,
            Random.Range(-spawnRadius, spawnRadius));

        pos.x = Mathf.Clamp(pos.x, -4.5f, 4.5f);
        pos.z = Mathf.Clamp(pos.z, -4.5f, 4.5f);

        Instantiate(prefab, pos, Quaternion.identity);
        activeBalls++;
    }

    public void NotifyBallDestroyed() => activeBalls = Mathf.Max(0, activeBalls - 1);
}