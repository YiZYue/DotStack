using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dot : MonoBehaviour
{
    public static Dot instance;
    public float bulltSpeed = 2;
    public Rigidbody2D rd;
    public int Atk;
  public enum BulAtk
    {
        Fire,
        Posion,
        Lightsight
    }
    public BulAtk bulAtk;
 
    void Awake()
    {
        instance = this;
    }

    void Start()
    {
      
    }

    void Update()
    {
        rd.velocity = new Vector2(bulltSpeed, 0);
        DestroySelf();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //if(other.CompareTag("enemy"))
        //{
        //   
        //    print(2);
        //}
        if(other.gameObject.TryGetComponent<Fight>(out Fight fight))
        {
            if (bulAtk == BulAtk.Fire)
            {
                SoundManager.instance.PlaySound(1);
            }
            else if (bulAtk == BulAtk.Posion)
            {
                SoundManager.instance.PlaySound(3);
            }
            else if (bulAtk == BulAtk.Lightsight)
            {
                SoundManager.instance.PlaySound(2);
            }
            Destroy(this.gameObject);
            fight.Hit(Atk);
        }
    }

    public void DestroySelf()
    {
        if (this.transform.position.x >= 13f)
        {
            Destroy(this.gameObject);
        }
    }


}
