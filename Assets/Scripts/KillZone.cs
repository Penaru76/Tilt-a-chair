using UnityEngine;
public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        GameManager.Instance?.RegisterLost();
        Destroy(other.gameObject);
    }
}