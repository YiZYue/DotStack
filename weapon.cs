using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weapon : MonoBehaviour
{
    public GameObject Fire;
    //public GameObject FireTarget;
    //public GameObject FireTargetEnemy;
    public GameObject Poison;
    public GameObject Lightsight;
    public GameObject FireShow;
    public GameObject PoisonShow;
    public GameObject LightsightShow;
    private Dictionary<KeyCode,GameObject> currentweapon = new Dictionary<KeyCode,GameObject>();
    public GameObject currentShowweapon;//当前武器，用于显示切换
    //public GameObject CurrentShowWeapon => currentShowweapon;//用于外部访问

    // Start is called before the first frame update
    void Start()
    {
        Inputweapon();//初始化字典
        StartShow();//初始化显示Fire
      
    }

    // Update is called once per frame
    void Update()
    {
        foreach(var keyValue in currentweapon) 
        {
            if (Input.GetKeyDown(keyValue.Key))
            {
                Show(keyValue.Key);
                break;
            }
        }
      
    }
    private void Inputweapon() 
    { 
        currentweapon.Clear();
        currentweapon.Add(KeyCode.Alpha1,Fire);
        currentweapon.Add(KeyCode.Alpha2,Poison);
        currentweapon.Add(KeyCode.Alpha3,Lightsight);
    }

    private void StartShow()
    {

        if (FireShow == null || PoisonShow == null || LightsightShow == null) return;
        
            FireShow.SetActive(true);
            PoisonShow.SetActive(false);
            LightsightShow.SetActive(false);
            currentShowweapon = FireShow;
        
    }
    public void Show(KeyCode key)
    {
      
         
         if (FireShow == null || PoisonShow == null || LightsightShow == null) return;
            FireShow.SetActive(false);
            PoisonShow.SetActive(false);
            LightsightShow.SetActive(false);
        

            switch (key) 
            {
                case KeyCode.Alpha1:
                    currentShowweapon=FireShow;
                    break;
                case KeyCode.Alpha2:
                    currentShowweapon = PoisonShow;
                    break;
                case KeyCode.Alpha3:
                    currentShowweapon = LightsightShow;
                    break;

            }
        currentShowweapon.SetActive(true);
    }
  
    public class Currentwepon
    {
     
    };
 }
    

