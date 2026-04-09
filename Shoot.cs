using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
   

    public GameObject FirePerfab;
    public GameObject PoisonPerfab;
    public GameObject LightsightPerfab;
    public weapon Weapon;
    public Transform target;
 
    void Start()
    {
      
    }

  
    void Update()
    {
        if (Weapon.currentShowweapon == Weapon.FireShow & Input.GetKeyDown(KeyCode.K))
        {  
            SpawnOneFire();
        }
        if(Weapon.currentShowweapon == Weapon.PoisonShow & Input.GetKeyDown(KeyCode.K))
        {
            SpawnOnePoison();
        }
         if(Weapon.currentShowweapon == Weapon.LightsightShow & Input.GetKeyDown(KeyCode.K))
        {
            SpawnOneLightsight();
        }

    }
    public void SpawnOneFire()
    {
        SoundManager.instance.PlaySound(0);
        GameObject Fire= GameObject.Instantiate(FirePerfab);
        Fire.transform.position = target.position;
        Fire.transform.rotation = target.rotation;
    }
    public void SpawnOnePoison()
    {
        SoundManager.instance.PlaySound(0);
        GameObject Shoot = GameObject.Instantiate(PoisonPerfab, target.position, target.rotation);
    }
    public void SpawnOneLightsight()
    {
        SoundManager.instance.PlaySound(0);
        GameObject Shoot = GameObject.Instantiate(LightsightPerfab, target.position, target.rotation);
    }
    
}
