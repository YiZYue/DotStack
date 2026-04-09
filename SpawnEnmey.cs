using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SpawnEnmey : MonoBehaviour
{
    public Transform[] spaPos;
    public GameObject EnmeyPerfab;
    public float spaInternal = 2f;//生成间隔
    public float minItn = 0.5f;//最小生成间隔
    public float deAmo = 0.02f;//每次减少间隔
    private float timer;
    public bool isWait = true;
    public float LevelTime = 5f;







    public GameObject nextLevelInfo;
    void Start()
    {

    }


    void Update()
    {

        Level();
  

    }


    public void Spwan()
    {
        if (spaPos.Length == 0 || EnmeyPerfab == null) return;
        int randomIndex = Random.Range(0, spaPos.Length);
        Transform spaPos_ = spaPos[randomIndex];
        GameObject ememy = Instantiate(EnmeyPerfab, spaPos_.position, spaPos_.rotation);

    }

    #region
    public void Test()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Spwan();
        }
    }
    #endregion 测试

    public void Level()
    {

        if (!isWait) return;
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Spwan();
            spaInternal = Mathf.Max(minItn, spaInternal - deAmo);
            timer = spaInternal;
        }
        StartCoroutine(NextLevel());

    }

    IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(LevelTime);
        isWait = false;
        nextLevelInfo.SetActive(true);
        yield return new WaitForSeconds(5f);
        nextLevelInfo.SetActive(false);
        isWait = true;
  
     
    }




  
           
    
    


 
}
