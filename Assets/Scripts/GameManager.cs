using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public class PawnInfo {
        public GameObject pawn = null;
        public int side = 0;
        public int x_coord = 0;
        public int y_coord = 0;
    }

    public SpinningPlatform[] spinning_platforms = new SpinningPlatform[4];
    public PawnInfo[] pawns = new PawnInfo[4];
    public PlatformManager platform_manager;

    public TextMeshPro dice_text;

    public int turn = 0;

    void enter_new_pawn(int dice)
    {
        GameObject obj = spinning_platforms[turn].Leave();
        obj.transform.parent = null;

        int platform_index = platform_manager.get_successor_index(turn, 0, 0, dice - 1);
        GameObject platform = platform_manager.platforms[platform_index];
        SmallPlatformScript platform_script = platform.GetComponentInChildren<SmallPlatformScript>();

        platform_script.Place(obj, platform);

        pawns[turn].pawn = obj;
        Vector3Int coord = platform_manager.get_coord_from_index(platform_index);
        pawns[turn].x_coord = coord.x;
        pawns[turn].y_coord = coord.y;
        pawns[turn].side = coord.z;
    }

    void play_existing_pawn(int dice)
    {
        GameObject obj = pawns[turn].pawn;

        int new_index = platform_manager.get_successor_index(pawns[turn].side, pawns[turn].x_coord, pawns[turn].y_coord, dice);

        GameObject platform = platform_manager.platforms[new_index];
        SmallPlatformScript platform_script = platform.GetComponentInChildren<SmallPlatformScript>();

        platform_script.Place(obj, platform);

        Vector3Int coord = platform_manager.get_coord_from_index(new_index);
        pawns[turn].x_coord = coord.x;
        pawns[turn].y_coord = coord.y;
        pawns[turn].side = coord.z;

        handle_returning_pawn(coord);
    }

    void handle_returning_pawn(Vector3Int moved_coord)
    {
        int collision_side = -1;

        for (int i = 0; i < pawns.Count(); i++)
        {
            if (i == turn)
                continue;

            if (
                pawns[i].x_coord == moved_coord.x &&
                pawns[i].y_coord == moved_coord.y &&
                pawns[i].side == moved_coord.z
                )
            {
                collision_side = i;
                break;
            }
        }
        if (collision_side != -1)
        {
            GameObject other_obj = pawns[collision_side].pawn;
            GameObject return_platform = platform_manager.get_platform(collision_side, 0, 0);
    
            SmallPlatformScript platform_script = return_platform.GetComponentInChildren<SmallPlatformScript>();
    
            platform_script.Place(other_obj, return_platform);
    
            pawns[collision_side].x_coord = 0;
            pawns[collision_side].y_coord = 0;
            pawns[collision_side].side = collision_side;

            handle_returning_pawn(new Vector3Int(0, 0, collision_side));
        }

    }

    public void make_move()
    {
        int dice = UnityEngine.Random.Range(1, 6);
        dice_text.text = dice.ToString();

        if (pawns[turn].pawn == null)
            enter_new_pawn(dice);
        else
            play_existing_pawn(dice);

        turn = (turn + 1) % 4;
    }

    void Start()
    {
        for (int i = 0; i < pawns.Length; i++)
            pawns[i] = new PawnInfo();

}

    void Update()
    {

    }
}
