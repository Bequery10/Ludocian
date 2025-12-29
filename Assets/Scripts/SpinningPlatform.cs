using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpinningPlatform : MonoBehaviour
{
    // Four symmetric positions on the platform (relative to center)
    public Vector3[] symmetricPositions;
    public List<GameObject> objects;

    public GameObject character_prefab;
    public float character_seperation = 1;
    public float character_height = 1;

    void Start()
    {
        float radius = transform.localScale.x * character_seperation;
        float height = transform.localScale.y * character_height;
        symmetricPositions = new Vector3[4];
        symmetricPositions[0] = new Vector3( radius, height, 0); // Right
        symmetricPositions[1] = new Vector3(-radius, height, 0); // Left
        symmetricPositions[2] = new Vector3(0, height,  radius); // Forward
        symmetricPositions[3] = new Vector3(0, height, -radius); // Back

        objects = new List<GameObject>();
        for (int i = 0; i < 4; i++)
        {
            objects.Add(Instantiate(character_prefab, transform.position + symmetricPositions[i], Quaternion.identity));
            objects[i].transform.parent = transform;
        }
    }

    void Update()
    {
        
    }

    public int GetCharacterCount()
    {
        return objects.Count;
    }

    public void Enter(GameObject gameobject) 
    {

    }

    public GameObject Leave()
    {
        if (objects.Count == 0) 
            return null;

        GameObject obj = objects[0];
        objects.RemoveAt(0);
        return obj;
    }

}