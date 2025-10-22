using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Other : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        EventCenter.Instanse.AddEventListener<Monster>(E_EventType.E_MonsterDead,Dead);
    }
    void Dead(object obj)
    {
        Debug.Log("其他类收到了事件");
    }

    void OnDestroy()
    {
        EventCenter.Instanse.RemoveEventListener<Monster>(E_EventType.E_MonsterDead,Dead);
    }
}
