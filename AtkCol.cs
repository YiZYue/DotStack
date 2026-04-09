using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtkCol : MonoBehaviour
{
    public Enemy e;
    private void OnTriggerEnter2D(Collider2D other)
    {
     
        if(other.gameObject.TryGetComponent<Fight>(out Fight fight))
        {
         
            fight.Hit(e.enemyAtk);
            
        }
    }
}
