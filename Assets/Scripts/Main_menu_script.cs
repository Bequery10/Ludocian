using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;
using System;

public class Main_menu_script : MonoBehaviour
{
    int[] dice_sum = new int[4] {0,0,0,0};

    public void OnPlayButton()
    {
        WriteScoresToFile();
        SceneManager.LoadScene("GameMenu");
    }

    // Called when Exit button is pressed
    public void OnExitButton()
    {
        Application.Quit();
        // If running in the editor, stop playing
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void OnFinishButton()
    {
        SceneManager.LoadScene("EndMenu");
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    
    // ...existing code...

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
}