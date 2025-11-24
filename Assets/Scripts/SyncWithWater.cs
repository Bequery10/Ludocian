using UnityEngine;

public class SyncWithWater : MonoBehaviour
{
    public float bobHeight = 0.003f;     // Vertical bobbing distance
    public float bobSpeed = 0.3f;           // Speed of vertical bobbing
    public float tiltAmplitudeX = 1f;     // Max tilt on X axis
    public float tiltAmplitudeZ = 3f;     // Max tilt on Z axis
    public float tiltSpeed = 0.3f;        // Speed of tilting

    private Vector3 basePosition;
    private Vector3 baseRotation;

    // Use float for smooth transition
    private float sign1, sign2, sign3;
    private float targetSign1, targetSign2, targetSign3;
    private float signTransitionSpeed = 0.5f; // Adjust for smoothness

    private float signUpdateTimer = 0f;
    private float signUpdateInterval = 5f; // Update every 5 seconds

    void Start()
    {
        basePosition = transform.position;
        baseRotation = transform.eulerAngles;

        // initialize signs to either -1 or 1
        RandomizeSigns();
        sign1 = targetSign1;
        sign2 = targetSign2;
        sign3 = targetSign3;
    }

    void Update()
    {
        // Update timer and refresh signs every interval
        signUpdateTimer += Time.deltaTime;
        if (signUpdateTimer >= signUpdateInterval)
        {
            RandomizeSigns();
            signUpdateTimer = 0f;
        }

        // Smoothly interpolate sign values
        sign1 = Mathf.Lerp(sign1, targetSign1, Time.deltaTime * signTransitionSpeed);
        sign2 = Mathf.Lerp(sign2, targetSign2, Time.deltaTime * signTransitionSpeed);
        sign3 = Mathf.Lerp(sign3, targetSign3, Time.deltaTime * signTransitionSpeed);

        float time = Time.time;

        // Vertical bobbing - primary water motion
        float bobY = Mathf.Sin(time * bobSpeed * Mathf.PI) * bobHeight;

        // Gentle tilting using different frequencies for organic feel
        float tiltX = Mathf.Sin(time * tiltSpeed * 0.8f) * tiltAmplitudeX;
        float tiltZ = Mathf.Cos(time * tiltSpeed * 0.6f) * tiltAmplitudeZ; // cosine for offset

        // Apply position and rotation
        transform.position = basePosition + new Vector3(0, bobY * sign1, 0);
        transform.eulerAngles = baseRotation + new Vector3(tiltX * sign2, 0, tiltZ * sign3);
    }

    void RandomizeSigns()
    {
        targetSign1 = Random.value < 0.5f ? -1f : 1f;
        targetSign2 = Random.value < 0.5f ? -1f : 1f;
        targetSign3 = Random.value < 0.5f ? -1f : 1f;
    }
}