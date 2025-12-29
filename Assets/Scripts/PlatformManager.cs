using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.RestService;
using UnityEngine;
using UnityEngine.TerrainUtils;
using UnityEngine.UIElements;

public class PlatformManager : MonoBehaviour
{
    public GameObject small_platform_prefab;
    public List<GameObject> platforms;

    public Vector2 team_platform_offsets = new Vector2(-0.16f, 0.25f);
    public Vector2Int platform_count    = new Vector2Int(3, 7);
    public Vector2 platform_size        = new Vector2(0.16f, 0.08f);

    public bool reposition = false;

    public Material material_0;
    public Material material_1;
    public Material material_2;
    public Material material_3;

    //void start_pawn(GameObject pawn_object, GameplayManager.Team team)
    //{
    //
    //}

    void create_platforms()
    {
        for (int s = 0; s < 4; s++)
        {
            for (int x = 0; x < platform_count.x; x++)
            {
                for (int y = 0; y < platform_count.y; y++) {
                    GameObject new_platform = Instantiate(small_platform_prefab, this.transform);
                    platforms.Add(new_platform);

                }
            }
        }

    }

    void position_platforms()
    {
        Vector3 top_right_corner = new Vector3(team_platform_offsets.x, 0, team_platform_offsets.y);
         
        for (int s = 0; s < 4; s++)
        {
            for (int x = 0; x < platform_count.x; x++){
                for (int y = 0; y < platform_count.y; y++){

                    if (s == 0)
                        top_right_corner = new Vector3(team_platform_offsets.x, 0, team_platform_offsets.y);
                    if (s == 1)
                        top_right_corner = new Vector3(team_platform_offsets.y, 0, -team_platform_offsets.x);
                    if (s == 2)
                        top_right_corner = new Vector3(-team_platform_offsets.x, 0, -team_platform_offsets.y);
                    if (s == 3)
                        top_right_corner = new Vector3(-team_platform_offsets.y, 0, team_platform_offsets.x);

                    platforms[get_index(s, x, platform_count.y - y - 1)].transform.SetLocalPositionAndRotation(
                        Quaternion.Euler(new Vector3(0, 90 * s, 0)) * new Vector3(x * platform_size.x, 0, y * platform_size.y) +
                        top_right_corner,
                        Quaternion.Euler(new Vector3(0, 90 + 90 * s, 0))
                    );

                }
            }
        }
        
    }

    public int get_index(int side, int coord_x, int coord_y)
    {
        return side * platform_count.x * platform_count.y + coord_y * platform_count.x + coord_x;
    }

    public Vector3Int get_coord_from_index(int index)
    {
        Vector3Int coord = new Vector3Int();
        coord.x = index % platform_count.x;
        coord.y = index / platform_count.x % platform_count.y;
        coord.z = index / platform_count.x / platform_count.y;
        return coord;
    }

    void Start()
    {
        create_platforms();
        position_platforms();

        for (int side = 0; side < 4; side++) { 
            for (int y = 1; y < platform_count.y; y++)
            {
                foreach (Renderer renderer in platforms[get_index(side, 1, y)].GetComponentsInChildren<Renderer>())
                {
                    if (side == 0)
                        renderer.material = material_0;
                    if (side == 1)
                        renderer.material = material_1;
                    if (side == 2)
                        renderer.material = material_2;
                    if (side == 3)
                        renderer.material = material_3;
                }
            }
        }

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

    public GameObject get_platform(int side, int x_coord, int y_coord)
    {
        return platforms[get_index(side, x_coord, y_coord)];
    }

    public int get_successor_index(int current_side, int current_x_coord, int current_y_coord, int successor)
    {
        for (int i = 0; i < successor; i++)
        {
            if (current_y_coord == 0 && current_x_coord < platform_count.x - 1)
            {
                current_x_coord++;
                continue;
            }

            if (current_x_coord == 0 && current_y_coord > 0) 
            {
                current_y_coord--;
                continue;
            }

            if (current_x_coord == platform_count.x - 1 && current_y_coord < platform_count.y - 1)
            {
                current_y_coord++;
                continue;
            }

            if (current_x_coord == platform_count.x - 1 && current_y_coord == platform_count.y - 1)
            {
                current_y_coord = platform_count.y - 1;
                current_x_coord = 0;
                current_side = (current_side + 1) % 4;
                continue;
            }

        }

        return get_index(current_side, current_x_coord, current_y_coord);
    }
}
