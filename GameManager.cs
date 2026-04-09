using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
 //   public int tol;
 
    public Text smp;
    public int curScore = 0;
    public static GameManager instance;
  
    private void Awake()
    {

        instance = this;
        UpdateUI();
    }
    void Start()
    {
     
    }


    void Update()
    {
  
    }

    public void AddScore(int amount)
    {
        curScore += amount;
        UpdateUI();
      
    }

    public void UpdateUI()
    {
        smp.text = curScore+"";
    }


    

    
}
