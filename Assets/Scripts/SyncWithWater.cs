using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class SyncWithWater : MonoBehaviour
{
    public float amplitudeX = 10f; // Max rotation angle on X
    public float amplitudeY = 5f; // Max rotation angle on Y
    public float period = 2f;      // Duration of one full motion cycle (seconds)
    private Vector3 baseRotation;

    private int[] directions = { -1, 1 };
    private int direction1;
    private int direction2;
    void Start()
    {
        baseRotation = transform.eulerAngles;
        direction1 = directions[Random.Range(0, directions.Length)];
        direction2 = directions[Random.Range(0, directions.Length)];
    }

    void Update()
    {
        float t = (Time.time % period) / period; // Normalized time [0,1] in the cycle

        // Harmonic motion using sine (starts and ends at 0)
        float rotX = Mathf.Sin(t * Mathf.PI * 2) * amplitudeX;
        float rotY = Mathf.Sin(t * Mathf.PI * 2 + Mathf.PI / 2) * amplitudeY; // phase offset for variety

        // Set rotation, always returning to baseRotation at the end of each period
        transform.eulerAngles = baseRotation + new Vector3(rotX * direction1, rotY * direction2, 0);
    }
}