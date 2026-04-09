using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class Enemy : MonoBehaviour,Fight
{
    public static Enemy instance;
    public float moveSpeed = 2f;
    public Animator ani;


    public float AtkCd = 1f;
    public float curAtkCd = 0f;
    public int enemyAtk;
    public Collider2D Col2DC;


    public int Hp,HpMax = 100;
    public Image EHpBar;
    public Image EHpOffect;
    public float hpSpeed = 0.5f;

    public int Score = 1;
    public float DieTime = 0f;
    public float curTime = 1f;

 


    void Awake()
    {
        instance = this;
    }


    void Start()
    {
        ani = GetComponent<Animator>();
    }

    void Update()
    {
        EveryFrame();
        UpdateHp();
    }

    public enum EnemyState
    {
        Move,
        Atk,
        
    }
    public EnemyState enemyState = EnemyState.Move;

    void EveryFrame()
    {
        switch (enemyState)
        {
            case EnemyState.Move:
                DoMove();
                break;
            case EnemyState.Atk:
                DoAtk();
                    break;
        }
    }


    public void DoMove()
    {
        this.transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (this.transform.position.x <= -5.55f)
        {
            enemyState = EnemyState.Atk;
        }
    }

    public void DoAtk()
    {
        curAtkCd -= Time.deltaTime;
        if(curAtkCd <= 0f)
        {
            ani.SetBool("isAtk", true);
            curAtkCd = AtkCd;
        }
    }
    void EnabliedAtkCollider()
    {
        Col2DC.enabled = true;
        SoundManager.instance.PlaySound(4);
    }
    void DisEnabliedAtkCollider()
    {
        Col2DC.enabled = false;
    }
   
     
    



    public void DoDie()
    {
        
        ani.SetBool("isDie", true);
        GameManager.instance.AddScore(Score);
      
        
    }

    void Dead()
    {
        curTime --;
        if(curTime <= DieTime)
        {
            Destroy(this.gameObject);
        }
       
    }



    public void Hit(int atk)
    {
        Hp -= atk;
        if (Hp <= 0)
        {
            DoDie();
        }
    }


 

    public void UpdateHp()
    {
        EHpBar.fillAmount = (float)Hp / (float)HpMax;
        if(EHpOffect.fillAmount > EHpBar.fillAmount)
        {
            EHpOffect.fillAmount = Mathf.Lerp(EHpOffect.fillAmount, EHpBar.fillAmount, hpSpeed * Time.deltaTime);
        }
    }


   
}
