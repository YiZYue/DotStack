using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour
{
   public  void StartGame()
    {
       SceneManager.LoadScene(1);
    }
    public void Back()
    {
        SceneManager.LoadScene(0);
    }
   public  void Author()
    {
        SceneManager.LoadScene(2);
    }
    public void Exit()
    {
     #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
     #else
            Application.Quit();
     #endif
    }
}

