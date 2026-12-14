using UnityEngine;
public class HoleTrigger : MonoBehaviour
{
    [SerializeField] private int points = 10;
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        GameManager.Instance?.AddScore(points);
        Destroy(other.gameObject);
    }
}