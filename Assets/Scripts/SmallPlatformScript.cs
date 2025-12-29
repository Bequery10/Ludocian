using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallPlatformScript : MonoBehaviour
{
    public float bobHeight = 0.003f;     // Vertical bobbing distance
    public float bobSpeed = 0.3f;        // Speed of vertical bobbing
    public float tiltAmplitudeX = 1f;    // Max tilt on X axis
    public float tiltAmplitudeZ = 3f;    // Max tilt on Z axis
    public float tiltSpeed = 0.3f;       // Speed of tilting

    public float rotationDuration = 1f;  // Duration in seconds
    public float fallingDuration = 2f;   // Duration in seconds
    public float placementDuration = 1.2f; 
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

    public GameObject Take_down()
    {
        // Find the child that is not named "bouncing_platform"
        Transform childToDetach = null;
        foreach (Transform child in transform)
        {
            if (child.name != "bouncing_platform")
            {
                childToDetach = child;
                break;
            }
        }

        if (childToDetach != null)
        {
            // Detach the child
            childToDetach.SetParent(null);

            StartCoroutine(TakeDownSequence(childToDetach));
        }

        return childToDetach.gameObject;
    }

    private IEnumerator TakeDownSequence(Transform childToDetach)
    {
        // Start both coroutines at the same time
        IEnumerator rotate = RotateOverTime(Vector3.forward * 90, rotationDuration);
        IEnumerator fall = FallDown(childToDetach, fallingDuration, 5f);

        // Wait for both to finish
        yield return StartCoroutine(RunCoroutinesTogether(rotate, fall));

        // Then run the third
        yield return StartCoroutine(RotateOverTime(Vector3.back * 90, rotationDuration));
    }

    private IEnumerator RunCoroutinesTogether(IEnumerator a, IEnumerator b)
    {
        bool aDone = false, bDone = false;

        // Start both
        Coroutine ca = StartCoroutine(Wrap(a, () => aDone = true));
        Coroutine cb = StartCoroutine(Wrap(b, () => bDone = true));

        // Wait for both to finish
        while (!aDone || !bDone)
            yield return null;
    }

    private IEnumerator Wrap(IEnumerator routine, System.Action onComplete)
    {
        yield return StartCoroutine(routine);
        onComplete();
    }

    IEnumerator FallDown(Transform obj, float duration, float distance)
    {
        Vector3 startPos = obj.position;
        Vector3 endPos = startPos + Vector3.down * distance;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            obj.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        obj.position = endPos;
    }

    IEnumerator RotateOverTime(Vector3 byAngles, float duration)
    {
        Quaternion from = transform.rotation;
        Quaternion to = transform.rotation * Quaternion.Euler(byAngles);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            transform.rotation = Quaternion.Slerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = to;
    }

    public void Place(GameObject character, GameObject previousPlatform)
    {
        foreach (Transform child in transform)
        {
            if (child.GetComponent<Pawn>() != null)
            {
                Take_down();
                break;
            }
        }
        
        // Detach the character from its current parent
        character.transform.SetParent(null);

        // Start the move animation coroutine
        StartCoroutine(MoveCharacter(character.transform, previousPlatform.transform.position, transform.position, placementDuration));
    }

    IEnumerator MoveCharacter(Transform character, Vector3 from, Vector3 to, float duration)
    {
        // Optional: add a jump arc for chess-like movement
        float arcHeight = 1f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            // Linear interpolation for X and Z
            Vector3 pos = Vector3.Lerp(from, to, t);
            // Add arc for Y
            pos.y += arcHeight * Mathf.Sin(Mathf.PI * t);
            character.position = pos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        character.position = to;
        // Attach character to this object
        character.SetParent(transform);
    }
}