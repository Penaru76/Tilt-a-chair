using UnityEngine;

public class BallCounter : MonoBehaviour
{
    void OnDestroy()
    {
        BallSpawner.Instance?.NotifyBallDestroyed();
    }
}