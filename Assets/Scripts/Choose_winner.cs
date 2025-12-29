using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Choose_winner : MonoBehaviour
{
    public TextMeshProUGUI text;
    int[] dice_sum = new int[4] {0,0,0,0};

    // Start is called before the first frame update
    void Start()
    {
        dice_sum = ReadScoresFromFile();
        int max_score = -1;
        int winner_index = -1;
        for (int i = 0; i < dice_sum.Length; i++)
        {
            if (dice_sum[i] > max_score)
            {
                max_score = dice_sum[i];
                winner_index = i;
            }
        }
        if (winner_index == 0)
        {
            text.text = "Black Pearl wins";
        }
        else if (winner_index == 1)
        {
            text.text = "Elizabeth Swann wins";
        }
        else if (winner_index == 2)
        {
            text.text = "Jack Sparrow wins";
        }
        else if (winner_index == 3)
        {
            text.text = "Davy Jones wins";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }


// ...existing code...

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
