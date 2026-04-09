using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.UI;


public class ATKWall : MonoBehaviour, Fight
{

    public static ATKWall instance;
    public int Hp = 10000;
    public int HpMax = 10000;
    public Image PHpBar;
    public Image PHpOffect;
    public float hpSpeed = 0.5f;
    public GameObject mp;
    




    void Awake()
    {
        instance = this;
    }


    void Start()
    {

    }
    void Update()
    {
        UpdateHp();
        OpenUI();

    }



    public void Hit(int atkPower)
    {

        Hp -= atkPower;
    }




    public void UpdateHp()
    {
        PHpBar.fillAmount = (float)Hp / (float)HpMax;
        if (PHpOffect.fillAmount > PHpBar.fillAmount)
        {
            PHpOffect.fillAmount = Mathf.Lerp(PHpOffect.fillAmount, PHpBar.fillAmount, hpSpeed * Time.deltaTime);
        }
    }


    public void OpenUI()
    {


        if (Hp <= 0)
        {
            mp.SetActive(true);
        }
    }
    
  
      
    

 }

