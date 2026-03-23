using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public float maxAngle = 25f;

    private float tiltX = 0f;
    private float tiltZ = 0f;

    void Update()
    {
        float inputX = 0f;
        float inputZ = 0f;

        if (Input.GetKey(KeyCode.S)) inputX = -0.5f;
        if (Input.GetKey(KeyCode.W)) inputX = 0.5f;
        if (Input.GetKey(KeyCode.A)) inputZ = 0.5f;
        if (Input.GetKey(KeyCode.D)) inputZ = -0.5f;

        tiltX += inputX * rotationSpeed * Time.deltaTime;
        tiltZ += inputZ * rotationSpeed * Time.deltaTime;

        tiltX = Mathf.Clamp(tiltX, -maxAngle, maxAngle);
        tiltZ = Mathf.Clamp(tiltZ, -maxAngle, maxAngle);

        transform.rotation = Quaternion.Euler(tiltX, 0f, tiltZ);
    }
    public void ResetTilt()
    {
    tiltX = 0f;
    tiltZ = 0f;
    transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }
}