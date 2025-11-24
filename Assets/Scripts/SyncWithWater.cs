using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class SyncWithWater : MonoBehaviour
{
    public float bobHeight = 0.002f;      // Vertical bobbing distance
    public float bobSpeed = 1f;         // Speed of vertical bobbing
    public float tiltAmplitudeX = 8f;   // Max tilt on X axis
    public float tiltAmplitudeZ = 5f;   // Max tilt on Z axis
    public float tiltSpeed = 0.7f;      // Speed of tilting
    
    private Vector3 basePosition;
    private Vector3 baseRotation;

    // three random sign variables that will be either 1 or -1
    private int sign1;
    private int sign2;
    private int sign3;

    private float signUpdateTimer = 0f;
    private float signUpdateInterval = 5f; // Update every 10 seconds

    void Start()
    {
        basePosition = transform.position;
        baseRotation = transform.eulerAngles;

        // initialize signs to either -1 or 1
        RandomizeSigns();
    }

    void Update()
    {
        // Update timer and refresh signs every 10 seconds
        signUpdateTimer += Time.deltaTime;
        if (signUpdateTimer >= signUpdateInterval)
        {
            RandomizeSigns();
            signUpdateTimer = 0f;
        }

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
        sign1 = Random.value < 0.5f ? -1 : 1;
        sign2 = Random.value < 0.5f ? -1 : 1;
        sign3 = Random.value < 0.5f ? -1 : 1;
    }
}