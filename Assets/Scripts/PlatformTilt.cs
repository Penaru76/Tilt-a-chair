using UnityEngine;

public class PlatformTilt : MonoBehaviour
{
    [Header("Настройки управления")]
    public float tiltSpeed = 40f;
    public float maxTiltAngle = 15f;

    private float currentXRotation = 0f;
    private float currentZRotation = 0f;

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            return;

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        currentZRotation += horizontalInput * tiltSpeed * Time.deltaTime;
        currentXRotation -= verticalInput * tiltSpeed * Time.deltaTime;

        currentZRotation = Mathf.Clamp(currentZRotation, -maxTiltAngle, maxTiltAngle);
        currentXRotation = Mathf.Clamp(currentXRotation, -maxTiltAngle, maxTiltAngle);

        transform.rotation = Quaternion.Euler(currentXRotation, 0f, currentZRotation);
    }
}