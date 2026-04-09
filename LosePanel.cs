using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LosePanel : MonoBehaviour
{

     void OnEnable()
    {
        Time.timeScale = 0f;
    }

    public void Resert()
    {
        SceneManager.LoadScene(0);
    }
}
