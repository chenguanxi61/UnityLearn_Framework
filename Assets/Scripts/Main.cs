using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    private void Awake()
    {
        EventCenter.Instanse.AddEventListener<Monster>(E_EventType.E_MonsterDead, monsterDead);
    }

  

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject obj = PoolManager.Instanse.GetObj("Cube",3);
            obj.transform.position = Vector3.zero;
            
        }
        if (Input.GetMouseButtonDown(1))
        {
            PoolManager.Instanse.GetObj("Sphere",2);
        }
        
    }

    

    void monsterDead(object obj)
    {
        Debug.Log("怪物死亡");
    }
    
   
}
