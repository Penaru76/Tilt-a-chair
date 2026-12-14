using UnityEngine;
public class TrapTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        GameManager.Instance?.RegisterTrap();
        Destroy(other.gameObject);
    }
}