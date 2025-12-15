using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.RestService;
using UnityEngine;
using UnityEngine.UIElements;

public class PlatformManager : MonoBehaviour
{
    public GameObject small_platform_prefab;
    public List<GameObject> platforms;

    public Vector2 team_platform_offsets = new Vector2(-0.16f, 0.25f);
    public Vector2Int platform_count    = new Vector2Int(3, 7);
    public Vector2 platform_size        = new Vector2(0.16f, 0.08f);

    public bool reposition = false;

    enum Team
    {
        A, B, C, D
    }

    void start_pawn(GameObject pawn_object, Team team)
    {

    }

    void create_platforms()
    {
        for (int x = 0; x < platform_count.x; x++)
        {
            for (int y = 0; y < platform_count.y; y++) {
                GameObject new_platform = Instantiate(small_platform_prefab, this.transform); 
                platforms.Add(new_platform);
            }
        }
    }

    void position_platforms()
    {
        Vector3 top_right_corner = new Vector3(team_platform_offsets.x, 0, team_platform_offsets.y);

        for (int x = 0; x < platform_count.x; x++){
            for (int y = 0; y < platform_count.y; y++){

                int index = y * platform_count.x + x;
                
                platforms[index].transform.SetLocalPositionAndRotation(
                    new Vector3(x * platform_size.x, 0, y * platform_size.y) +
                    top_right_corner,
                    Quaternion.Euler(new Vector3(0, 90, 0))
                );

            }
        }
        
    }

    void Start()
    {
        create_platforms();
        position_platforms();
    }

    void Update()
    {
        if (reposition)
        {
            if (platforms.Count < platform_count.x * platform_count.y)
                create_platforms();
            position_platforms();
        }
    }
}
