using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Main_menu_script : MonoBehaviour
{

    public void OnPlayButton()
    {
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

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    // Called when Play button is pressed
}