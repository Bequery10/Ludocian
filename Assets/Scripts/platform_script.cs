using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class platform_script : MonoBehaviour
{
    // Four symmetric positions on the platform (relative to center)
    public Vector3[] symmetricPositions;
    public GameObject[] objectsToPlace;
    void Start()
    {
        float radius = transform.localScale.x * 0.5f;
        symmetricPositions = new Vector3[4];
        symmetricPositions[0] = new Vector3( radius, 0, 0); // Right
        symmetricPositions[1] = new Vector3(-radius, 0, 0); // Left
        symmetricPositions[2] = new Vector3(0, 0,  radius); // Forward
        symmetricPositions[3] = new Vector3(0, 0, -radius); // Back

        objectsToPlace = new GameObject[4];
        for (int i = 0; i < 4; i++)
        {
            objectsToPlace[i] = Instantiate(Resources.Load<GameObject>("Prefabs/Object" + i), transform.position + symmetricPositions[i], Quaternion.identity);
            objectsToPlace[i].transform.parent = transform;
        }

    
    }

    void Update()
    {
        
    }



    void Leave(GameObject obj)
    {
        for (int i = 0; i < objectsToPlace.Length; i++)
        {
            if (objectsToPlace[i] != null)
            {

            }
        }
    }

}