using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using System.Diagnostics;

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
    public TextMeshProUGUI speak_bubble_text;
    public TextMeshProUGUI turn_informatic_text;

    public int turn = 0;

    string ai_content;
    IEnumerable<int> elizabeth_swann_lines;
    IEnumerable<int> davy_jones_lines;
    IEnumerable<int> black_pearl_lines;
    IEnumerable<int> jack_sparrow_lines;

    int[] dice_sum = new int[4] {0,0,0,0};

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

        dice_sum = ReadScoresFromFile();
        dice_sum[turn] += dice;
        WriteScoresToFile();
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

        dice_sum = ReadScoresFromFile();
        dice_sum[turn] += dice;
        WriteScoresToFile();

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

    string getBetween(string strSource, int start, string strEnd)
    {
        if (strSource.Contains(strEnd))
        {
            int Start, End;
            Start = start;
            End = strSource.IndexOf(strEnd, Start);
            return strSource.Substring(Start, End - Start);
        }

        return "";
    }

    public void make_move()
    {
        int dice = UnityEngine.Random.Range(1, 6);
        dice_text.text = dice.ToString();

        if (pawns[turn].pawn == null)
            enter_new_pawn(dice);
        else
            play_existing_pawn(dice);

        if (turn == 0) turn_informatic_text.text = "Elizabeth Swann's Move";
        if (turn == 1) turn_informatic_text.text = "Jack Sparrow's Move";
        if (turn == 2) turn_informatic_text.text = "Davy Jones' Move";
        if (turn == 3) turn_informatic_text.text = "Black Pearl's Move";

        if (turn == 0) speak_bubble_text.text = getBetween(ai_content, elizabeth_swann_lines.ElementAt(UnityEngine.Random.Range(0, elizabeth_swann_lines.Count() - 1)), "\\");
        if (turn == 1) speak_bubble_text.text = getBetween(ai_content, jack_sparrow_lines.ElementAt(UnityEngine.Random.Range(0, jack_sparrow_lines.Count() - 1)), "\\");
        if (turn == 2) speak_bubble_text.text = getBetween(ai_content, davy_jones_lines.ElementAt(UnityEngine.Random.Range(0, davy_jones_lines.Count() - 1)), "\\");
        if (turn == 3) speak_bubble_text.text = getBetween(ai_content, black_pearl_lines.ElementAt(UnityEngine.Random.Range(0, black_pearl_lines.Count() - 1)), "\\");

        turn = (turn + 1) % 4;
    }

    void Start()
    {
        for (int i = 0; i < pawns.Length; i++)
            pawns[i] = new PawnInfo();

        ai_content = "";
        try
        {
            RunScriptWithTimeout("get_ai_response", 5);
            ai_content = File.ReadAllText("Assets/Scripts/dist/dialog.json");
            if (ai_content == null || ai_content.Length < 10)
            {
                ai_content = File.ReadAllText("Assets/Scripts/dist/backup_dialog.json");
            }
        }
        catch (Exception e)
        {
            ai_content = File.ReadAllText("Assets/Scripts/dist/backup_dialog.json");
        }

        if (string.IsNullOrEmpty(ai_content) || ai_content.Length < 10)
        {
            ai_content = File.ReadAllText("Assets/Scripts/dist/backup_dialog.json");
        }

        elizabeth_swann_lines = ai_content.AllIndexesOf("Elizabeth Swann: ");
        davy_jones_lines = ai_content.AllIndexesOf("Davy Jones: ");
        black_pearl_lines = ai_content.AllIndexesOf("Black Pearl: ");
        jack_sparrow_lines = ai_content.AllIndexesOf("Jack Sparrow: ");
    }

    void Update()
    {

    }

    void RunScriptWithTimeout(string fileName, int timeoutSeconds)
    {
        string filePath = Path.Combine("Assets/Scripts/dist", fileName);
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = filePath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using (Process process = new Process())
        {
            process.StartInfo = startInfo;
            process.Start();
            if (!process.WaitForExit(timeoutSeconds * 1000))
            {
                process.Kill();
                UnityEngine.Debug.LogWarning("Script execution timed out and was terminated.");
            }
            else
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                UnityEngine.Debug.Log("Script output: " + output);
                if (!string.IsNullOrEmpty(error))
                    UnityEngine.Debug.LogError("Script error: " + error);
            }
        }
    }

    void WriteScoresToFile()
    {
        string path = "Assets/Scripts/scores.txt";
        string content = string.Join(",", dice_sum);
        try
        {
            File.WriteAllText(path, content);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError("Failed to write scores: " + e.Message);
        }
    }

    int[] ReadScoresFromFile()
    {
        string path = "Assets/Scripts/scores.txt";
        try
        {
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                return content.Split(',').Select(int.Parse).ToArray();
            }
            else
            {
                UnityEngine.Debug.LogWarning("Scores file not found.");
                return new int[4] {0,0,0,0};
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError("Failed to read scores: " + e.Message);
            return new int[4] {0,0,0,0};
        }
    }
}